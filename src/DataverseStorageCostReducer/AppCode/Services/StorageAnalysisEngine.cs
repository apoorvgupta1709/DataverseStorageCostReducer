using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using DataverseStorageCostReducer.AppCode.Helpers;
using DataverseStorageCostReducer.AppCode.Models;

namespace DataverseStorageCostReducer.AppCode.Services
{
    public class StorageAnalysisEngine
    {
        private readonly IOrganizationService _service;
        private readonly DataverseMetadataService _metadataService;
        private readonly AttachmentAnalyzer _attachmentAnalyzer;
        private readonly AuditLogAnalyzer _auditAnalyzer;
        private readonly AsyncJobAnalyzer _asyncJobAnalyzer;

        public StorageAnalysisEngine(IOrganizationService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _metadataService = new DataverseMetadataService(service);
            _attachmentAnalyzer = new AttachmentAnalyzer(service);
            _auditAnalyzer = new AuditLogAnalyzer(service);
            _asyncJobAnalyzer = new AsyncJobAnalyzer(service);
        }

        public CostAnalysisResult RunComprehensiveAudit(
            decimal dbRatePerGb = 40m,
            decimal fileRatePerGb = 10m,
            decimal logRatePerGb = 10m,
            Action<int, string>? progressCallback = null,
            Func<bool>? cancelCheck = null)
        {
            var result = new CostAnalysisResult();

            // 1. Metadata scan
            progressCallback?.Invoke(10, "Fetching table definitions...");
            var tables = _metadataService.RetrieveAllTablesMetadata(msg => progressCallback?.Invoke(15, msg));
            if (cancelCheck != null && cancelCheck()) return result;

            // 2. Fetch record counts for priority standard & custom business tables
            progressCallback?.Invoke(25, "Sampling and calculating table record counts...");
            PopulateTableRecordCounts(tables, progressCallback, cancelCheck);
            result.Tables = tables;

            if (cancelCheck != null && cancelCheck()) return result;

            // 3. Scan Attachments
            progressCallback?.Invoke(60, "Auditing Email and Note attachments...");
            result.AttachmentGroups = _attachmentAnalyzer.AnalyzeAttachmentDistribution(msg => progressCallback?.Invoke(65, msg));

            // Set file table sizes from attachment scan
            var fileTable = result.Tables.FirstOrDefault(t => t.LogicalName == "activitymimeattachment");
            if (fileTable != null)
            {
                long emailAttachBytes = result.AttachmentGroups.Where(g => !g.ExtensionOrMime.StartsWith("note")).Sum(g => g.TotalSizeBytes);
                fileTable.RecordCount = result.AttachmentGroups.Sum(g => g.Count);
                if (emailAttachBytes > 0)
                {
                    fileTable.EstimatedAvgRowSizeBytes = (double)emailAttachBytes / Math.Max(1, fileTable.RecordCount);
                }
            }

            if (cancelCheck != null && cancelCheck()) return result;

            // 4. Scan Audit Partitions
            progressCallback?.Invoke(75, "Auditing Dataverse Audit Log partitions...");
            result.AuditPartitions = _auditAnalyzer.RetrieveAuditPartitions(msg => progressCallback?.Invoke(80, msg));
            result.AuditSummary = _auditAnalyzer.GetAuditSummary(result.AuditPartitions);

            var auditTable = result.Tables.FirstOrDefault(t => t.LogicalName == "audit");
            if (auditTable != null && result.AuditPartitions.Count > 0)
            {
                auditTable.RecordCount = result.AuditSummary.TotalAuditRecordCount > 0 ? result.AuditSummary.TotalAuditRecordCount : 50000;
                auditTable.EstimatedAvgRowSizeBytes = (result.AuditSummary.TotalAuditSizeMB * 1024.0 * 1024.0) / Math.Max(1, auditTable.RecordCount);
            }

            if (cancelCheck != null && cancelCheck()) return result;

            // 5. Scan Async Operations
            progressCallback?.Invoke(85, "Auditing System Jobs & AsyncOperationBase bloat...");
            var (asyncSummary, asyncBreakdowns) = _asyncJobAnalyzer.AnalyzeAsyncJobs(msg => progressCallback?.Invoke(90, msg));
            result.AsyncSummary = asyncSummary;
            result.AsyncJobBreakdowns = asyncBreakdowns;

            var asyncTable = result.Tables.FirstOrDefault(t => t.LogicalName == "asyncoperation");
            if (asyncTable != null)
            {
                asyncTable.RecordCount = asyncSummary.TotalJobsCount;
            }

            // 6. Compute Cost Breakdown and 80/20 Pareto Drivers
            progressCallback?.Invoke(95, "Calculating enterprise cost models and Pareto drivers...");
            CostCalculator.CalculateCostsAndDrivers(result, dbRatePerGb, fileRatePerGb, logRatePerGb);

            // Compute potential savings
            result.PotentialMonthlySavingsUsd = asyncSummary.PotentialMonthlySavingsUsd;
            if (result.AuditPartitions.Count > 1)
            {
                // Delete oldest partition
                result.PotentialMonthlySavingsUsd += result.AuditPartitions[0].EstimatedMonthlyCostUsd;
            }

            progressCallback?.Invoke(100, "Storage & Cost Audit completed successfully.");
            return result;
        }

        private void PopulateTableRecordCounts(
            List<TableStorageItem> tables,
            Action<int, string>? progressCallback,
            Func<bool>? cancelCheck)
        {
            // Focus on high-frequency and business-critical tables
            var priorityNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "asyncoperation", "audit", "activitymimeattachment", "annotation",
                "email", "account", "contact", "incident", "opportunity",
                "lead", "task", "appointment", "phonecall", "activitypointer",
                "plugintracelog", "principalobjectaccess", "workflowlog"
            };

            var targets = tables.Where(t => priorityNames.Contains(t.LogicalName) || t.IsCustomEntity).ToList();
            var tableMap = targets.ToDictionary(t => t.LogicalName, StringComparer.OrdinalIgnoreCase);

            progressCallback?.Invoke(20, "Fetching instant Dataverse server-side record snapshot...");

            // 1. Instant snapshot via native RetrieveTotalRecordCountRequest (1-2 single server calls)
            var pendingLiveQuery = new List<TableStorageItem>();
            try
            {
                var allNames = targets.Select(t => t.LogicalName).ToList();
                for (int i = 0; i < allNames.Count; i += 150)
                {
                    if (cancelCheck != null && cancelCheck()) return;
                    var chunk = allNames.Skip(i).Take(150).ToArray();
                    var req = new Microsoft.Crm.Sdk.Messages.RetrieveTotalRecordCountRequest
                    {
                        EntityNames = chunk
                    };

                    var resp = (Microsoft.Crm.Sdk.Messages.RetrieveTotalRecordCountResponse)_service.Execute(req);
                    if (resp.EntityRecordCountCollection != null)
                    {
                        foreach (var kvp in resp.EntityRecordCountCollection)
                        {
                            if (tableMap.TryGetValue(kvp.Key, out var item))
                            {
                                if (kvp.Value >= 0)
                                {
                                    item.RecordCount = kvp.Value;
                                }
                                else
                                {
                                    // -1 indicates entity snapshot not yet indexed by server -> requires live count
                                    pendingLiveQuery.Add(item);
                                }
                            }
                        }
                    }
                }
            }
            catch
            {
                // Fallback to parallel live queries if snapshot request is unavailable
                pendingLiveQuery.AddRange(targets);
            }

            // Always ensure high-frequency and priority tables get exact live aggregate precision
            foreach (var p in targets.Where(t => priorityNames.Contains(t.LogicalName)))
            {
                if (!pendingLiveQuery.Contains(p))
                {
                    pendingLiveQuery.Add(p);
                }
            }

            // If snapshot returned 0 for any custom table, queue for live verification
            foreach (var t in targets.Where(t => t.RecordCount == 0 && !pendingLiveQuery.Contains(t)))
            {
                pendingLiveQuery.Add(t);
            }

            if (pendingLiveQuery.Count == 0)
            {
                progressCallback?.Invoke(55, $"Instant snapshot completed for {targets.Count} tables.");
                return;
            }

            // 2. High-speed multi-threaded parallel execution (MaxDegreeOfParallelism = 8)
            int totalPending = pendingLiveQuery.Count;
            int processed = 0;

            progressCallback?.Invoke(28, $"Running high-speed parallel count for {totalPending} tables...");

            var parallelOptions = new System.Threading.Tasks.ParallelOptions
            {
                MaxDegreeOfParallelism = 8
            };

            System.Threading.Tasks.Parallel.ForEach(pendingLiveQuery, parallelOptions, (t, state) =>
            {
                if (cancelCheck != null && cancelCheck())
                {
                    state.Stop();
                    return;
                }

                try
                {
                    string idAttr = !string.IsNullOrEmpty(t.PrimaryIdAttribute) ? t.PrimaryIdAttribute : $"{t.LogicalName}id";
                    string fetch = $@"
                        <fetch aggregate='true'>
                          <entity name='{t.LogicalName}'>
                            <attribute name='{idAttr}' aggregate='count' alias='total' />
                          </entity>
                        </fetch>";

                    var ec = _service.RetrieveMultiple(new FetchExpression(fetch));
                    if (ec.Entities.Count > 0 && ec.Entities[0].Contains("total"))
                    {
                        var val = (AliasedValue)ec.Entities[0]["total"];
                        t.RecordCount = Convert.ToInt64(val.Value);
                    }
                }
                catch
                {
                    // Fallback to top-1 existence check if aggregate is not supported for this entity
                    try
                    {
                        var quickQ = new QueryExpression(t.LogicalName) { TopCount = 1 };
                        var quickRes = _service.RetrieveMultiple(quickQ);
                        t.RecordCount = quickRes.Entities.Count;
                    }
                    catch
                    {
                        t.RecordCount = 0;
                    }
                }

                int current = System.Threading.Interlocked.Increment(ref processed);
                if (current % 10 == 0 || current == totalPending)
                {
                    int pct = 28 + (int)((current / (double)totalPending) * 30);
                    progressCallback?.Invoke(pct, $"Precision count: {t.DisplayName} ({current}/{totalPending})...");
                }
            });
        }
    }
}
