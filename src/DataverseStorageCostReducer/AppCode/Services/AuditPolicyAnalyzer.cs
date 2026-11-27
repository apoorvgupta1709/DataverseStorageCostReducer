using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Messages;
using Microsoft.Xrm.Sdk.Metadata;
using DataverseStorageCostReducer.AppCode.Models;

namespace DataverseStorageCostReducer.AppCode.Services
{
    public class AuditPolicyAnalyzer
    {
        private readonly IOrganizationService _service;

        private static readonly HashSet<string> HighChurnTables = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "plugintracelog", "asyncoperation", "workflowlog", "audit", "trace-log",
            "bulkoperationlog", "importlog", "syncerror", "mailboxtrackingfolder"
        };

        public AuditPolicyAnalyzer(IOrganizationService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
        }

        public List<AuditPolicyItem> GetAuditedEntities(Action<int, string>? progress = null)
        {
            var results = new List<AuditPolicyItem>();

            progress?.Invoke(10, "Retrieving entity audit metadata...");

            var req = new RetrieveAllEntitiesRequest
            {
                EntityFilters = EntityFilters.Entity | EntityFilters.Attributes,
                RetrieveAsIfPublished = true
            };

            var resp = (RetrieveAllEntitiesResponse)_service.Execute(req);
            if (resp.EntityMetadata == null) return results;

            int total = resp.EntityMetadata.Length;
            int current = 0;

            foreach (var meta in resp.EntityMetadata)
            {
                current++;
                if (current % 25 == 0)
                {
                    int pct = 10 + (int)((current / (double)total) * 85);
                    progress?.Invoke(pct, $"Analyzing audit policy: {meta.DisplayName?.UserLocalizedLabel?.Label ?? meta.LogicalName} ({current}/{total})...");
                }

                bool isEntityAudited = meta.IsAuditEnabled?.Value ?? false;
                var auditedAttrs = new List<string>();

                if (meta.Attributes != null)
                {
                    foreach (var attr in meta.Attributes)
                    {
                        if (attr.IsAuditEnabled?.Value == true)
                        {
                            auditedAttrs.Add(attr.LogicalName);
                        }
                    }
                }

                // If entity audit is enabled OR it has audited attributes
                if (isEntityAudited || auditedAttrs.Count > 0)
                {
                    string churn = "Normal";
                    if (HighChurnTables.Contains(meta.LogicalName))
                    {
                        churn = "CRITICAL (High Churn / Noise)";
                    }
                    else if (auditedAttrs.Count > 30)
                    {
                        churn = "HIGH (>30 Columns Audited)";
                    }
                    else if (auditedAttrs.Count > 15)
                    {
                        churn = "Medium";
                    }

                    results.Add(new AuditPolicyItem
                    {
                        DisplayName = meta.DisplayName?.UserLocalizedLabel?.Label ?? meta.LogicalName,
                        LogicalName = meta.LogicalName,
                        IsEntityAuditEnabled = isEntityAudited,
                        AuditedAttributesCount = auditedAttrs.Count,
                        TotalAttributesCount = meta.Attributes?.Length ?? 0,
                        ChurnRisk = churn,
                        AuditedAttributeNames = auditedAttrs,
                        IsCustomEntity = meta.IsCustomEntity ?? false
                    });
                }
            }

            progress?.Invoke(100, $"Found {results.Count} tables with active audit policies.");
            return results.OrderByDescending(r => r.ChurnRisk.StartsWith("CRITICAL"))
                          .ThenByDescending(r => r.AuditedAttributesCount)
                          .ToList();
        }

        public bool SetEntityAuditEnabled(string entityLogicalName, bool enableAudit)
        {
            var retrieveReq = new RetrieveEntityRequest
            {
                LogicalName = entityLogicalName,
                EntityFilters = EntityFilters.Entity,
                RetrieveAsIfPublished = true
            };

            var retrieveResp = (RetrieveEntityResponse)_service.Execute(retrieveReq);
            var entityMeta = retrieveResp.EntityMetadata;

            entityMeta.IsAuditEnabled = new BooleanManagedProperty(enableAudit);

            var updateReq = new UpdateEntityRequest
            {
                Entity = entityMeta
            };

            _service.Execute(updateReq);
            return true;
        }

        public bool SetAttributeAuditEnabled(string entityLogicalName, string attributeLogicalName, bool enableAudit)
        {
            var retrieveReq = new RetrieveAttributeRequest
            {
                EntityLogicalName = entityLogicalName,
                LogicalName = attributeLogicalName,
                RetrieveAsIfPublished = true
            };

            var retrieveResp = (RetrieveAttributeResponse)_service.Execute(retrieveReq);
            var attrMeta = retrieveResp.AttributeMetadata;

            attrMeta.IsAuditEnabled = new BooleanManagedProperty(enableAudit);

            var updateReq = new UpdateAttributeRequest
            {
                EntityName = entityLogicalName,
                Attribute = attrMeta
            };

            _service.Execute(updateReq);
            return true;
        }
    }
}
