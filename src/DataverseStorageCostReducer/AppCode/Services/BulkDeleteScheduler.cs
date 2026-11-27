using System;
using System.Collections.Generic;
using Microsoft.Crm.Sdk.Messages;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using DataverseStorageCostReducer.AppCode.Models;

namespace DataverseStorageCostReducer.AppCode.Services
{
    public class BulkDeleteScheduler
    {
        private readonly IOrganizationService _service;

        public BulkDeleteScheduler(IOrganizationService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
        }

        public List<RecurringBulkDeleteJob> GetRecurringBulkDeleteJobs()
        {
            var results = new List<RecurringBulkDeleteJob>();

            var qe = new QueryExpression("asyncoperation")
            {
                ColumnSet = new ColumnSet(
                    "asyncoperationid", "name", "statecode", "statuscode",
                    "recurrencepattern", "postponeuntil", "startedon", "completedon"),
                Criteria = new FilterExpression(LogicalOperator.And)
            };

            // OperationType 13 = Bulk Delete
            qe.Criteria.AddCondition("operationtype", ConditionOperator.Equal, 13);
            qe.Orders.Add(new OrderExpression("createdon", OrderType.Descending));
            qe.TopCount = 100;

            var response = _service.RetrieveMultiple(qe);
            foreach (var entity in response.Entities)
            {
                int stateCode = entity.GetAttributeValue<OptionSetValue>("statecode")?.Value ?? 0;
                int statusCode = entity.GetAttributeValue<OptionSetValue>("statuscode")?.Value ?? 0;

                string stateDesc = stateCode switch
                {
                    0 => "Ready",
                    1 => "Suspended",
                    2 => "Locked",
                    3 => "Completed",
                    _ => stateCode.ToString()
                };

                string statusDesc = statusCode switch
                {
                    0 => "Waiting For Resources",
                    10 => "Waiting",
                    20 => "In Progress",
                    21 => "Pausing",
                    22 => "Canceling",
                    30 => "Succeeded",
                    31 => "Failed",
                    32 => "Canceled",
                    _ => statusCode.ToString()
                };

                results.Add(new RecurringBulkDeleteJob
                {
                    AsyncOperationId = entity.Id,
                    Name = entity.GetAttributeValue<string>("name") ?? "Bulk Deletion Job",
                    State = stateDesc,
                    Status = statusDesc,
                    RecurrencePattern = entity.GetAttributeValue<string>("recurrencepattern") ?? "One-off",
                    NextRunTime = entity.GetAttributeValue<DateTime?>("postponeuntil"),
                    LastRunTime = entity.GetAttributeValue<DateTime?>("startedon") ?? entity.GetAttributeValue<DateTime?>("completedon")
                });
            }

            return results;
        }

        public Guid ScheduleRecurringBulkDelete(
            string jobName,
            QueryExpression query,
            string recurrencePattern,
            DateTime startDateTime)
        {
            var req = new BulkDeleteRequest
            {
                JobName = jobName,
                QuerySet = new[] { query },
                StartDateTime = startDateTime.ToUniversalTime(),
                RecurrencePattern = recurrencePattern,
                SendEmailNotification = false,
                ToRecipients = new Guid[0],
                CCRecipients = new Guid[0]
            };

            var resp = (BulkDeleteResponse)_service.Execute(req);
            return resp.JobId;
        }

        public static QueryExpression CreateCompletedWorkflowsQuery(int olderThanDays)
        {
            var qe = new QueryExpression("asyncoperation")
            {
                ColumnSet = new ColumnSet("asyncoperationid")
            };
            qe.Criteria.AddCondition("operationtype", ConditionOperator.Equal, 10); // Workflow
            qe.Criteria.AddCondition("statecode", ConditionOperator.Equal, 3); // Completed
            qe.Criteria.AddCondition("statuscode", ConditionOperator.Equal, 30); // Succeeded
            qe.Criteria.AddCondition("completedon", ConditionOperator.OlderThanXDays, olderThanDays);
            return qe;
        }

        public static QueryExpression CreateFailedJobsQuery(int olderThanDays)
        {
            var qe = new QueryExpression("asyncoperation")
            {
                ColumnSet = new ColumnSet("asyncoperationid")
            };
            qe.Criteria.AddCondition("statecode", ConditionOperator.Equal, 3); // Completed
            qe.Criteria.AddCondition("statuscode", ConditionOperator.Equal, 31); // Failed
            qe.Criteria.AddCondition("completedon", ConditionOperator.OlderThanXDays, olderThanDays);
            return qe;
        }

        public static QueryExpression CreatePluginTraceLogsQuery(int olderThanDays)
        {
            var qe = new QueryExpression("plugintracelog")
            {
                ColumnSet = new ColumnSet("plugintracelogid")
            };
            qe.Criteria.AddCondition("createdon", ConditionOperator.OlderThanXDays, olderThanDays);
            return qe;
        }

        public static QueryExpression CreateOldAttachmentsQuery(int olderThanDays)
        {
            var qe = new QueryExpression("annotation")
            {
                ColumnSet = new ColumnSet("annotationid")
            };
            qe.Criteria.AddCondition("isdocument", ConditionOperator.Equal, true);
            qe.Criteria.AddCondition("createdon", ConditionOperator.OlderThanXDays, olderThanDays);
            return qe;
        }
    }
}
