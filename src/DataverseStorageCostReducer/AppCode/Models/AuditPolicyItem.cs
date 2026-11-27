using System.Collections.Generic;

namespace DataverseStorageCostReducer.AppCode.Models
{
    public class AuditPolicyItem
    {
        public string DisplayName { get; set; } = string.Empty;
        public string LogicalName { get; set; } = string.Empty;
        public bool IsEntityAuditEnabled { get; set; }
        public int AuditedAttributesCount { get; set; }
        public int TotalAttributesCount { get; set; }
        public string ChurnRisk { get; set; } = "Normal";
        public List<string> AuditedAttributeNames { get; set; } = new List<string>();
        public bool IsCustomEntity { get; set; }
    }
}
