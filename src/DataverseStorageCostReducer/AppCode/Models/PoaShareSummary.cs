using System.Collections.Generic;

namespace DataverseStorageCostReducer.AppCode.Models
{
    public class PoaShareSummary
    {
        public long TotalEstimatedPoaRows { get; set; }
        public int DisabledUsersWithSharesCount { get; set; }
        public long SharesToDisabledUsersCount { get; set; }
        public List<PoaEntityBreakdown> EntityBreakdowns { get; set; } = new List<PoaEntityBreakdown>();
        public List<PoaDisabledUserItem> DisabledUsersWithShares { get; set; } = new List<PoaDisabledUserItem>();
    }

    public class PoaEntityBreakdown
    {
        public string EntityLogicalName { get; set; } = string.Empty;
        public string EntityDisplayName { get; set; } = string.Empty;
        public long EstimatedShareCount { get; set; }
        public string RiskLevel { get; set; } = "Low";
    }

    public class PoaDisabledUserItem
    {
        public System.Guid SystemUserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string DomainName { get; set; } = string.Empty;
        public int ActiveShareCount { get; set; }
    }
}
