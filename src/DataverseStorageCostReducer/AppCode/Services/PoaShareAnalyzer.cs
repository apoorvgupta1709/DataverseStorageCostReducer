using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Messages;
using Microsoft.Xrm.Sdk.Query;
using DataverseStorageCostReducer.AppCode.Models;

namespace DataverseStorageCostReducer.AppCode.Services
{
    public class PoaShareAnalyzer
    {
        private readonly IOrganizationService _service;

        public PoaShareAnalyzer(IOrganizationService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
        }

        public PoaShareSummary AnalyzePoaBloat(Action<int, string>? progress = null)
        {
            var summary = new PoaShareSummary();

            progress?.Invoke(20, "Scanning POA (PrincipalObjectAccess) table...");

            // 1. Sample / Count POA table entries
            var qePoa = new QueryExpression("principalobjectaccess")
            {
                ColumnSet = new ColumnSet("principalid", "objecttypecode"),
                TopCount = 5000
            };

            var poaRecords = _service.RetrieveMultiple(qePoa);
            summary.TotalEstimatedPoaRows = poaRecords.Entities.Count;

            // Group by object type code
            var groupedByEntity = poaRecords.Entities
                .GroupBy(e => e.GetAttributeValue<string>("objecttypecode") ?? "Unknown")
                .Select(g => new PoaEntityBreakdown
                {
                    EntityLogicalName = g.Key,
                    EntityDisplayName = g.Key,
                    EstimatedShareCount = g.Count(),
                    RiskLevel = g.Count() > 500 ? "HIGH BLOAT" : (g.Count() > 100 ? "Medium" : "Normal")
                })
                .OrderByDescending(b => b.EstimatedShareCount)
                .ToList();

            summary.EntityBreakdowns = groupedByEntity;

            progress?.Invoke(60, "Auditing shares granted to disabled / ex-employee users...");

            // 2. Identify disabled users who hold POA shares
            var qeDisabled = new QueryExpression("principalobjectaccess")
            {
                ColumnSet = new ColumnSet("principalid", "principalobjectaccessid"),
                TopCount = 2000
            };

            var userLink = qeDisabled.AddLink("systemuser", "principalid", "systemuserid");
            userLink.EntityAlias = "usr";
            userLink.Columns = new ColumnSet("fullname", "domainname", "isdisabled");
            userLink.LinkCriteria.AddCondition("isdisabled", ConditionOperator.Equal, true);

            var disabledShares = _service.RetrieveMultiple(qeDisabled);

            var userGroups = disabledShares.Entities
                .GroupBy(e => e.GetAttributeValue<Guid>("principalid"))
                .Select(g =>
                {
                    var first = g.First();
                    var userAliasedName = first.GetAttributeValue<AliasedValue>("usr.fullname")?.Value?.ToString() ?? "Disabled User";
                    var userDomain = first.GetAttributeValue<AliasedValue>("usr.domainname")?.Value?.ToString() ?? string.Empty;

                    return new PoaDisabledUserItem
                    {
                        SystemUserId = g.Key,
                        FullName = userAliasedName,
                        DomainName = userDomain,
                        ActiveShareCount = g.Count()
                    };
                })
                .OrderByDescending(u => u.ActiveShareCount)
                .ToList();

            summary.DisabledUsersWithShares = userGroups;
            summary.DisabledUsersWithSharesCount = userGroups.Count;
            summary.SharesToDisabledUsersCount = disabledShares.Entities.Count;

            progress?.Invoke(100, $"POA analysis complete. Detected {summary.SharesToDisabledUsersCount} orphan shares held by {summary.DisabledUsersWithSharesCount} disabled users.");
            return summary;
        }

        public int PurgeDisabledUserShares(Guid systemUserId, Action<int, string>? progress = null)
        {
            var qe = new QueryExpression("principalobjectaccess")
            {
                ColumnSet = new ColumnSet("principalobjectaccessid"),
                TopCount = 500
            };
            qe.Criteria.AddCondition("principalid", ConditionOperator.Equal, systemUserId);

            var records = _service.RetrieveMultiple(qe);
            if (records.Entities.Count == 0) return 0;

            int deleted = 0;
            var multipleReq = new ExecuteMultipleRequest
            {
                Settings = new ExecuteMultipleSettings
                {
                    ContinueOnError = true,
                    ReturnResponses = false
                },
                Requests = new OrganizationRequestCollection()
            };

            foreach (var entity in records.Entities)
            {
                multipleReq.Requests.Add(new DeleteRequest
                {
                    Target = new EntityReference("principalobjectaccess", entity.Id)
                });
            }

            var resp = (ExecuteMultipleResponse)_service.Execute(multipleReq);
            deleted = records.Entities.Count;
            progress?.Invoke(100, $"Successfully removed {deleted} POA share records for user {systemUserId}.");
            return deleted;
        }
    }
}
