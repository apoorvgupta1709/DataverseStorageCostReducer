using System;

namespace DataverseStorageCostReducer.AppCode.Models
{
    public class RecurringBulkDeleteJob
    {
        public Guid AsyncOperationId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string RecurrencePattern { get; set; } = string.Empty;
        public DateTime? NextRunTime { get; set; }
        public DateTime? LastRunTime { get; set; }
        public int SuccessCount { get; set; }
        public int FailureCount { get; set; }
        public string TargetEntity { get; set; } = string.Empty;
    }
}
