using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Xrm.Sdk;
using XrmToolBox.Extensibility;
using XrmToolBox.Extensibility.Interfaces;
using DataverseStorageCostReducer.AppCode.Helpers;
using DataverseStorageCostReducer.AppCode.Models;
using DataverseStorageCostReducer.AppCode.Services;

namespace DataverseStorageCostReducer.UI
{
    public partial class StorageReducerControl : PluginControlBase, IXrmToolBoxPluginControl
    {
        private CostAnalysisResult? _currentResult;
        private List<AuditPolicyItem>? _auditPolicies;
        private PoaShareSummary? _poaSummary;
        private bool _isCanceling = false;

        public StorageReducerControl()
        {
            InitializeComponent();
        }

        private void StorageReducerControl_Load(object sender, EventArgs e)
        {
            // Default archive path to user's Documents folder
            txtArchivePath.Text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Dataverse_Storage_Archive");
            SetupLightDataGridViewStyles();
        }

        private void SetupLightDataGridViewStyles()
        {
            Color lightBg = Color.White;
            Color altBg = Color.FromArgb(248, 250, 252);
            Color headerBg = Color.FromArgb(241, 245, 249);
            Color textDark = Color.FromArgb(15, 23, 42);
            Color gridLine = Color.FromArgb(226, 232, 240);

            var grids = new[]
            {
                dgvTables, dgvAttachments, dgvAudit, dgvAsync,
                dgvAuditPolicies, dgvBulkDeleteJobs, dgvPoaDisabledUsers, dgvPoaEntities
            };

            foreach (var dgv in grids)
            {
                dgv.EnableHeadersVisualStyles = false;
                dgv.BackgroundColor = lightBg;
                dgv.DefaultCellStyle.BackColor = lightBg;
                dgv.DefaultCellStyle.ForeColor = textDark;
                dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 242, 254);
                dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(3, 105, 161);
                dgv.AlternatingRowsDefaultCellStyle.BackColor = altBg;
                dgv.GridColor = gridLine;
                dgv.BorderStyle = BorderStyle.None;
                dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

                dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
                dgv.ColumnHeadersDefaultCellStyle.BackColor = headerBg;
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = textDark;
                dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
                dgv.ColumnHeadersHeight = 34;
            }
        }

        #region Main Footprint Scan & Dashboard

        private void btnScan_Click(object sender, EventArgs e)
        {
            if (Service == null)
            {
                MessageBox.Show("Please connect to a Dataverse environment first using XrmToolBox.", "Not Connected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _isCanceling = false;
            btnScan.Enabled = false;
            btnCancel.Enabled = true;
            progressBar.Visible = true;
            progressBar.Value = 0;
            lblStatus.Text = "Calculating Dataverse Storage Footprint & Capacity Allocations...";

            WorkAsync(new WorkAsyncInfo
            {
                Message = "Analyzing Dataverse Storage Consumption & Cost Drivers across Database, File, and Log tiers...",
                Work = (worker, args) =>
                {
                    var engine = new StorageAnalysisEngine(Service);
                    var result = engine.RunComprehensiveAudit(
                        dbRatePerGb: 40m,
                        fileRatePerGb: 10m,
                        logRatePerGb: 10m,
                        progressCallback: (percent, msg) =>
                        {
                            worker.ReportProgress(percent, msg);
                        },
                        cancelCheck: () => _isCanceling);

                    if (ConnectionDetail != null)
                    {
                        result.OrganizationName = ConnectionDetail.OrganizationFriendlyName ?? ConnectionDetail.Organization ?? "Dataverse Org";
                        result.OrganizationUrl = ConnectionDetail.WebApplicationUrl ?? string.Empty;
                    }

                    args.Result = result;
                },
                ProgressChanged = (args) =>
                {
                    progressBar.Value = Math.Min(100, Math.Max(0, args.ProgressPercentage));
                    if (args.UserState is string statusMsg)
                    {
                        lblStatus.Text = statusMsg;
                    }
                },
                PostWorkCallBack = (args) =>
                {
                    btnScan.Enabled = true;
                    btnCancel.Enabled = false;
                    progressBar.Visible = false;

                    if (args.Error != null)
                    {
                        lblStatus.Text = "Error during audit: " + args.Error.Message;
                        MessageBox.Show("Audit failed: " + args.Error.Message, "Audit Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (args.Result is CostAnalysisResult result)
                    {
                        _currentResult = result;
                        RenderDashboardResults(result);
                        lblStatus.Text = $"Audit complete. Scanned {result.Tables.Count} tables. Found {result.Top80PercentDrivers.Count} top 80% cost drivers. Total Storage: {result.OverallTotalGB:F2} GB.";
                    }
                }
            });
        }

        private void RenderDashboardResults(CostAnalysisResult result)
        {
            // 1. Top Metrics Cards
            lblCardStorageVal.Text = $"{result.OverallTotalGB:F2} GB";
            lblCardBillVal.Text = $"${result.TotalMonthlyCost:N2}";
            lblCardSavingsVal.Text = $"${result.PotentialMonthlySavingsUsd:N2}";
            lblCardDriversVal.Text = $"{result.Top80PercentDrivers.Count} Tables";

            // 2. Feed Storage Tier Visualizer & ROI Simulator
            storageTierVisualizer1.SetData(result);

            // 3. Populate Table Breakdown Grid
            ApplyTableFilter();

            // 4. Populate Attachments Grid
            dgvAttachments.DataSource = null;
            dgvAttachments.DataSource = result.AttachmentGroups.Select(g => new
            {
                FileType = g.ExtensionOrMime,
                FilesCount = g.Count.ToString("N0"),
                SizeMB = $"{g.TotalSizeMB:F2} MB",
                SizeGB = $"{g.TotalSizeGB:F3} GB",
                MonthlyCost = $"${g.EstimatedMonthlyCostUsd:N2}"
            }).ToList();

            // 5. Populate Audit Partitions Grid
            dgvAudit.DataSource = null;
            dgvAudit.DataSource = result.AuditPartitions.Select(p => new
            {
                Partition = p.PartitionNumber,
                Start = p.StartDate.ToString("yyyy-MM-dd"),
                End = p.EndDate.ToString("yyyy-MM-dd"),
                SizeMB = $"{p.SizeMB:F2} MB",
                MonthlyCost = $"${p.EstimatedMonthlyCostUsd:N2}",
                Deletable = p.CanBeDeleted ? "YES (Oldest)" : "Locked (Active)"
            }).ToList();

            // 6. Populate Async Operations Grid
            dgvAsync.DataSource = null;
            dgvAsync.DataSource = result.AsyncJobBreakdowns.Select(j => new
            {
                Operation = j.OperationType,
                Status = j.Status,
                JobCount = j.Count.ToString("N0"),
                EstimatedSizeMB = $"{j.EstimatedSizeMB:F2} MB",
                MonthlyCost = $"${j.EstimatedMonthlyCostUsd:N2}",
                Purgeable = j.IsRecommendedForPurge ? "YES (Safe to Purge)" : "No (Active/Waiting)"
            }).ToList();
        }

        private void ApplyTableFilter()
        {
            if (_currentResult == null) return;

            string search = txtSearchTable.Text.Trim();
            bool paretoOnly = chkParetoOnly.Checked;

            var filtered = _currentResult.Tables.AsEnumerable();

            if (paretoOnly)
            {
                filtered = filtered.Where(t => t.IsTop80PercentDriver);
            }

            if (!string.IsNullOrEmpty(search))
            {
                filtered = filtered.Where(t =>
                    t.DisplayName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    t.LogicalName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            dgvTables.DataSource = null;
            dgvTables.DataSource = filtered.OrderByDescending(t => t.MonthlyCostUsd).Select(t => new
            {
                Name = t.DisplayName,
                LogicalName = t.LogicalName,
                Category = t.Category.ToString(),
                Records = t.RecordCount.ToString("N0"),
                SizeMB = $"{t.EstimatedTotalMB:F2} MB",
                SizeGB = $"{t.EstimatedTotalGB:F3} GB",
                MonthlyCost = $"${t.MonthlyCostUsd:N2}",
                AnnualCost = $"${t.AnnualCostUsd:N2}",
                ShareOfCost = $"{t.PercentageOfTotalStorage:F2}%",
                Driver80 = t.IsTop80PercentDriver ? "★ TOP 80%" : ""
            }).ToList();
        }

        private void txtSearchTable_TextChanged(object sender, EventArgs e) => ApplyTableFilter();
        private void chkParetoOnly_CheckedChanged(object sender, EventArgs e) => ApplyTableFilter();

        private void btnCancel_Click(object sender, EventArgs e)
        {
            _isCanceling = true;
            lblStatus.Text = "Canceling operation...";
        }

        #endregion

        #region Feature 1: Table & Column Audit Policy Auditor

        private void btnLoadAuditPolicies_Click(object sender, EventArgs e)
        {
            if (Service == null)
            {
                MessageBox.Show("Please connect to Dataverse first.", "Not Connected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnLoadAuditPolicies.Enabled = false;
            lblStatus.Text = "Scanning Dataverse metadata for audited tables & columns...";
            progressBar.Visible = true;
            progressBar.Value = 0;

            WorkAsync(new WorkAsyncInfo
            {
                Message = "Retrieving entity and attribute audit policies...",
                Work = (worker, args) =>
                {
                    var analyzer = new AuditPolicyAnalyzer(Service);
                    args.Result = analyzer.GetAuditedEntities((pct, msg) => worker.ReportProgress(pct, msg));
                },
                ProgressChanged = (args) =>
                {
                    progressBar.Value = Math.Min(100, Math.Max(0, args.ProgressPercentage));
                    if (args.UserState is string msg) lblStatus.Text = msg;
                },
                PostWorkCallBack = (args) =>
                {
                    btnLoadAuditPolicies.Enabled = true;
                    progressBar.Visible = false;

                    if (args.Error != null)
                    {
                        MessageBox.Show("Failed to audit policies: " + args.Error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (args.Result is List<AuditPolicyItem> items)
                    {
                        _auditPolicies = items;
                        ApplyAuditPolicyFilter();
                        lblStatus.Text = $"Audited {items.Count} tables with active audit configurations.";
                    }
                }
            });
        }

        private void ApplyAuditPolicyFilter()
        {
            if (_auditPolicies == null) return;

            string search = txtSearchAuditPolicies.Text.Trim();
            var list = _auditPolicies.AsEnumerable();

            if (!string.IsNullOrEmpty(search))
            {
                list = list.Where(p =>
                    p.DisplayName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    p.LogicalName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    p.ChurnRisk.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            dgvAuditPolicies.DataSource = null;
            dgvAuditPolicies.DataSource = list.Select(p => new
            {
                Table = p.DisplayName,
                LogicalName = p.LogicalName,
                EntityAudit = p.IsEntityAuditEnabled ? "YES" : "No",
                AuditedColumns = p.AuditedAttributesCount,
                TotalColumns = p.TotalAttributesCount,
                NoiseRisk = p.ChurnRisk,
                Type = p.IsCustomEntity ? "Custom" : "Standard"
            }).ToList();
        }

        private void txtSearchAuditPolicies_TextChanged(object sender, EventArgs e) => ApplyAuditPolicyFilter();

        private void btnDisableSelectedAudit_Click(object sender, EventArgs e)
        {
            if (Service == null || dgvAuditPolicies.CurrentRow == null)
            {
                MessageBox.Show("Please select a table row first.", "Select Table", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string logicalName = dgvAuditPolicies.CurrentRow.Cells["LogicalName"]?.Value?.ToString() ?? string.Empty;
            if (string.IsNullOrEmpty(logicalName)) return;

            var prompt = MessageBox.Show(
                $"Disable audit logging for table '{logicalName}'?\n\nThis will prevent future audit log bloat and save storage costs.",
                "Confirm Disable Table Audit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (prompt != DialogResult.Yes) return;

            WorkAsync(new WorkAsyncInfo
            {
                Message = $"Disabling audit for '{logicalName}'...",
                Work = (worker, args) =>
                {
                    var analyzer = new AuditPolicyAnalyzer(Service);
                    analyzer.SetEntityAuditEnabled(logicalName, false);
                },
                PostWorkCallBack = (args) =>
                {
                    if (args.Error != null)
                    {
                        MessageBox.Show("Failed to update audit policy: " + args.Error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show($"Audit disabled successfully for '{logicalName}'!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        btnLoadAuditPolicies_Click(sender, e);
                    }
                }
            });
        }

        private void btnDisableHighChurn_Click(object sender, EventArgs e)
        {
            if (Service == null || _auditPolicies == null)
            {
                MessageBox.Show("Please scan audit policies first.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var highChurn = _auditPolicies.Where(p => p.ChurnRisk.StartsWith("CRITICAL")).ToList();
            if (highChurn.Count == 0)
            {
                MessageBox.Show("No critical high-churn noise tables found with active auditing.", "All Clean", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var prompt = MessageBox.Show(
                $"Found {highChurn.Count} high-churn noise tables (e.g. {string.Join(", ", highChurn.Take(3).Select(t => t.LogicalName))}).\n\nDisable auditing on these tables to stop massive log bloat?",
                "Disable High-Churn Table Audits",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (prompt != DialogResult.Yes) return;

            WorkAsync(new WorkAsyncInfo
            {
                Message = "Disabling audit on high-churn tables...",
                Work = (worker, args) =>
                {
                    var analyzer = new AuditPolicyAnalyzer(Service);
                    int count = 0;
                    foreach (var item in highChurn)
                    {
                        analyzer.SetEntityAuditEnabled(item.LogicalName, false);
                        count++;
                        worker.ReportProgress((int)((count / (double)highChurn.Count) * 100), $"Disabled audit for {item.LogicalName}");
                    }
                },
                PostWorkCallBack = (args) =>
                {
                    if (args.Error != null)
                    {
                        MessageBox.Show("Error updating high-churn audits: " + args.Error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show($"Successfully disabled audit logging on {highChurn.Count} noise tables!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        btnLoadAuditPolicies_Click(sender, e);
                    }
                }
            });
        }

        #endregion

        #region Feature 2: 1-Click Native Recurring Bulk Delete Scheduler

        private void btnRefreshBulkJobs_Click(object sender, EventArgs e)
        {
            if (Service == null)
            {
                MessageBox.Show("Please connect to Dataverse first.", "Not Connected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnRefreshBulkJobs.Enabled = false;
            lblStatus.Text = "Retrieving native recurring bulk delete operations...";

            WorkAsync(new WorkAsyncInfo
            {
                Message = "Querying asyncoperation for recurring bulk delete jobs...",
                Work = (worker, args) =>
                {
                    var scheduler = new BulkDeleteScheduler(Service);
                    args.Result = scheduler.GetRecurringBulkDeleteJobs();
                },
                PostWorkCallBack = (args) =>
                {
                    btnRefreshBulkJobs.Enabled = true;
                    if (args.Error != null)
                    {
                        MessageBox.Show("Failed to query bulk delete jobs: " + args.Error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (args.Result is List<RecurringBulkDeleteJob> jobs)
                    {
                        dgvBulkDeleteJobs.DataSource = null;
                        dgvBulkDeleteJobs.DataSource = jobs.Select(j => new
                        {
                            JobName = j.Name,
                            State = j.State,
                            Status = j.Status,
                            Recurrence = j.RecurrencePattern,
                            NextRun = j.NextRunTime?.ToString("yyyy-MM-dd HH:mm") ?? "N/A",
                            LastRun = j.LastRunTime?.ToString("yyyy-MM-dd HH:mm") ?? "N/A"
                        }).ToList();

                        lblStatus.Text = $"Found {jobs.Count} recurring bulk delete operations in Dataverse.";
                    }
                }
            });
        }

        private void ScheduleBulkJob(string jobName, Microsoft.Xrm.Sdk.Query.QueryExpression query, string recurrencePattern)
        {
            if (Service == null)
            {
                MessageBox.Show("Please connect to Dataverse first.", "Not Connected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var prompt = MessageBox.Show(
                $"Provision native Dataverse recurring bulk delete job:\n\nJob Name: {jobName}\nRecurrence: Daily\n\nThis job will run asynchronously inside Microsoft Dataverse automatically.",
                "Confirm Bulk Delete Schedule",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (prompt != DialogResult.Yes) return;

            WorkAsync(new WorkAsyncInfo
            {
                Message = $"Scheduling {jobName}...",
                Work = (worker, args) =>
                {
                    var scheduler = new BulkDeleteScheduler(Service);
                    var jobId = scheduler.ScheduleRecurringBulkDelete(
                        jobName: jobName,
                        query: query,
                        recurrencePattern: recurrencePattern,
                        startDateTime: DateTime.UtcNow.AddMinutes(5));
                    args.Result = jobId;
                },
                PostWorkCallBack = (args) =>
                {
                    if (args.Error != null)
                    {
                        MessageBox.Show("Failed to schedule job: " + args.Error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show($"Bulk Delete Job '{jobName}' provisioned successfully in Dataverse!", "Job Scheduled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        btnRefreshBulkJobs_Click(this, EventArgs.Empty);
                    }
                }
            });
        }

        private void btnQuickScheduleCompletedJobs_Click(object sender, EventArgs e)
        {
            var query = BulkDeleteScheduler.CreateCompletedWorkflowsQuery(30);
            ScheduleBulkJob("AutoPurge: Completed System Jobs (>30 Days)", query, "FREQ=DAILY;INTERVAL=1;");
        }

        private void btnQuickScheduleFailedJobs_Click(object sender, EventArgs e)
        {
            var query = BulkDeleteScheduler.CreateFailedJobsQuery(60);
            ScheduleBulkJob("AutoPurge: Failed Async Jobs (>60 Days)", query, "FREQ=DAILY;INTERVAL=1;");
        }

        private void btnQuickSchedulePluginLogs_Click(object sender, EventArgs e)
        {
            var query = BulkDeleteScheduler.CreatePluginTraceLogsQuery(14);
            ScheduleBulkJob("AutoPurge: Plugin Trace Logs (>14 Days)", query, "FREQ=DAILY;INTERVAL=1;");
        }

        private void btnQuickScheduleAttachments_Click(object sender, EventArgs e)
        {
            var query = BulkDeleteScheduler.CreateOldAttachmentsQuery(365);
            ScheduleBulkJob("AutoPurge: Inactive Notes (>365 Days)", query, "FREQ=DAILY;INTERVAL=1;");
        }

        #endregion

        #region Feature 5: POA (PrincipalObjectAccess) Share Bloat Inspector

        private void btnScanPoa_Click(object sender, EventArgs e)
        {
            if (Service == null)
            {
                MessageBox.Show("Please connect to Dataverse first.", "Not Connected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnScanPoa.Enabled = false;
            lblStatus.Text = "Auditing PrincipalObjectAccess (POA) table bloat & orphaned shares...";
            progressBar.Visible = true;
            progressBar.Value = 0;

            WorkAsync(new WorkAsyncInfo
            {
                Message = "Scanning POA shares and matching disabled users...",
                Work = (worker, args) =>
                {
                    var analyzer = new PoaShareAnalyzer(Service);
                    args.Result = analyzer.AnalyzePoaBloat((pct, msg) => worker.ReportProgress(pct, msg));
                },
                ProgressChanged = (args) =>
                {
                    progressBar.Value = Math.Min(100, Math.Max(0, args.ProgressPercentage));
                    if (args.UserState is string msg) lblStatus.Text = msg;
                },
                PostWorkCallBack = (args) =>
                {
                    btnScanPoa.Enabled = true;
                    progressBar.Visible = false;

                    if (args.Error != null)
                    {
                        MessageBox.Show("POA analysis failed: " + args.Error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (args.Result is PoaShareSummary summary)
                    {
                        _poaSummary = summary;
                        lblPoaTotalVal.Text = $"Sampled Rows: {summary.TotalEstimatedPoaRows:N0}";
                        lblPoaDisabledCountVal.Text = $"Disabled Users: {summary.DisabledUsersWithSharesCount:N0}";
                        lblPoaSharesVal.Text = $"Orphan Shares to Purge: {summary.SharesToDisabledUsersCount:N0}";

                        dgvPoaDisabledUsers.DataSource = null;
                        dgvPoaDisabledUsers.DataSource = summary.DisabledUsersWithShares.Select(u => new
                        {
                            FullName = u.FullName,
                            Domain = u.DomainName,
                            ActiveShares = u.ActiveShareCount,
                            UserId = u.SystemUserId
                        }).ToList();

                        dgvPoaEntities.DataSource = null;
                        dgvPoaEntities.DataSource = summary.EntityBreakdowns.Select(b => new
                        {
                            Entity = b.EntityDisplayName,
                            ShareCount = b.EstimatedShareCount.ToString("N0"),
                            Risk = b.RiskLevel
                        }).ToList();

                        lblStatus.Text = $"POA scan complete. Identified {summary.SharesToDisabledUsersCount} orphan shares held by {summary.DisabledUsersWithSharesCount} disabled users.";
                    }
                }
            });
        }

        private void btnCleanDisabledUserShares_Click(object sender, EventArgs e)
        {
            if (Service == null || dgvPoaDisabledUsers.CurrentRow == null)
            {
                MessageBox.Show("Please select a disabled user from the table first.", "Select User", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var userIdVal = dgvPoaDisabledUsers.CurrentRow.Cells["UserId"]?.Value;
            var userNameVal = dgvPoaDisabledUsers.CurrentRow.Cells["FullName"]?.Value?.ToString() ?? "Selected User";

            if (userIdVal is not Guid userId) return;

            var prompt = MessageBox.Show(
                $"Remove all POA shares granted to disabled user '{userNameVal}'?\n\nThis will free up database capacity and optimize query execution plans.",
                "Confirm POA Clean",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (prompt != DialogResult.Yes) return;

            WorkAsync(new WorkAsyncInfo
            {
                Message = $"Removing shares for '{userNameVal}'...",
                Work = (worker, args) =>
                {
                    var analyzer = new PoaShareAnalyzer(Service);
                    args.Result = analyzer.PurgeDisabledUserShares(userId);
                },
                PostWorkCallBack = (args) =>
                {
                    if (args.Error != null)
                    {
                        MessageBox.Show("Failed to purge shares: " + args.Error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show($"Removed {args.Result} orphan POA share records successfully!", "Shares Cleaned", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        btnScanPoa_Click(sender, e);
                    }
                }
            });
        }

        #endregion

        #region Feature 3: Azure Blob Offloader & AzCopy Automation

        private void btnGenerateAzCopyScript_Click(object sender, EventArgs e)
        {
            string storageAccount = txtAzureAccount.Text.Trim();
            string containerName = txtAzureContainer.Text.Trim();
            string sasToken = txtAzureSasToken.Text.Trim();
            string archiveDir = txtArchivePath.Text.Trim();

            if (string.IsNullOrWhiteSpace(storageAccount))
            {
                MessageBox.Show("Please enter an Azure Storage Account Name.", "Required Field", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAzureAccount.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(containerName))
            {
                containerName = "dataverse-archive";
                txtAzureContainer.Text = containerName;
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "PowerShell Script (*.ps1)|*.ps1";
                sfd.FileName = "Export-DataverseToAzureBlob.ps1";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string scriptContent = AzCopyScriptGenerator.GeneratePowerShellScript(
                        storageAccount: storageAccount,
                        containerName: containerName,
                        sasToken: sasToken,
                        localArchiveDirectory: archiveDir);

                    File.WriteAllText(sfd.FileName, scriptContent, System.Text.Encoding.UTF8);

                    MessageBox.Show(
                        $"Azure Blob Offloader script generated successfully at:\n{sfd.FileName}\n\nRun this script in PowerShell to offload all attachments with 99.8% cost savings!",
                        "AzCopy Script Ready",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
        }

        #endregion

        #region Feature 4 & Purge Wizard Execution

        private void btnBrowseArchive_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Select Destination Folder for Archived Attachments";
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    txtArchivePath.Text = fbd.SelectedPath;
                }
            }
        }

        private void btnPurgeWizard_Click(object sender, EventArgs e)
        {
            tabControlMain.SelectedTab = tabPurge;
        }

        private void btnDeleteOldestPartition_Click(object sender, EventArgs e)
        {
            if (Service == null) return;
            if (_currentResult?.AuditPartitions == null || _currentResult.AuditPartitions.Count == 0)
            {
                MessageBox.Show("No audit partitions found. Please run the Storage Audit first.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var oldest = _currentResult.AuditPartitions.FirstOrDefault(p => p.CanBeDeleted);
            if (oldest == null)
            {
                MessageBox.Show("There is only 1 partition or no deletable partition available. Microsoft Dataverse requires retaining at least the active audit partition.", "Cannot Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var prompt = MessageBox.Show(
                $"Are you sure you want to delete the oldest audit partition ending on {oldest.EndDate:yyyy-MM-dd}?\n\n" +
                $"Estimated Size: {oldest.SizeMB:F2} MB\n" +
                $"Estimated Monthly Savings: ${oldest.EstimatedMonthlyCostUsd:N2}\n\n" +
                "THIS ACTION CANNOT BE UNDONE.",
                "Confirm Audit Partition Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (prompt != DialogResult.Yes) return;

            WorkAsync(new WorkAsyncInfo
            {
                Message = $"Deleting audit partition up to {oldest.EndDate:yyyy-MM-dd}...",
                Work = (worker, args) =>
                {
                    var analyzer = new AuditLogAnalyzer(Service);
                    analyzer.DeleteOldestAuditPartition(oldest.EndDate);
                },
                PostWorkCallBack = (args) =>
                {
                    if (args.Error != null)
                    {
                        MessageBox.Show("Failed to delete partition: " + args.Error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show("Audit partition deleted successfully! Re-running audit to update metrics.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        btnScan_Click(sender, e);
                    }
                }
            });
        }

        private void btnExecutePurge_Click(object sender, EventArgs e)
        {
            if (Service == null)
            {
                MessageBox.Show("Please connect to Dataverse first.", "Not Connected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var config = new PurgeConfig
            {
                IsDryRun = chkDryRun.Checked,
                ArchiveBeforePurge = chkArchiveBeforePurge.Checked,
                ArchiveDestinationPath = txtArchivePath.Text,
                OlderThanDays = (int)numOlderThanDays.Value,
                PurgeEmailAttachments = chkPurgeEmailAttachments.Checked,
                PurgeNotesAttachments = chkPurgeNotes.Checked,
                PurgeCompletedAsyncWorkflows = chkPurgeCompletedWorkflows.Checked,
                PurgeFailedAsyncJobs = chkPurgeFailedAsync.Checked,
                PurgeCanceledAsyncJobs = chkPurgeCanceledAsync.Checked,
                PurgePluginTraceLogs = chkPurgePluginTraceLogs.Checked,
                PurgePluginTraceLogsExceptionsOnly = chkPluginTraceExceptionsOnly.Checked,
                OffloadToAzureBlob = !string.IsNullOrWhiteSpace(txtAzureAccount.Text),
                AzureStorageAccount = txtAzureAccount.Text.Trim(),
                AzureContainerName = txtAzureContainer.Text.Trim(),
                AzureSasToken = txtAzureSasToken.Text.Trim()
            };

            if (!config.PurgeEmailAttachments && !config.PurgeNotesAttachments &&
                !config.PurgeCompletedAsyncWorkflows && !config.PurgeFailedAsyncJobs &&
                !config.PurgeCanceledAsyncJobs && !config.PurgePluginTraceLogs)
            {
                MessageBox.Show("Please select at least one purge target category.", "No Category Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string modeText = config.IsDryRun ? "DRY RUN SIMULATION" : "LIVE PURGE & DELETION";
            var confirm = MessageBox.Show(
                $"Execute {modeText}?\n\n" +
                $"Retention Threshold: Older than {config.OlderThanDays} days\n" +
                $"Archive to Disk: {(config.ArchiveBeforePurge ? "YES (" + config.ArchiveDestinationPath + ")" : "NO")}\n" +
                $"Purge Plugin Trace Logs: {(config.PurgePluginTraceLogs ? "YES" : "NO")}\n" +
                $"Offload to Azure Blob: {(config.OffloadToAzureBlob ? "YES" : "NO")}\n\n" +
                (config.IsDryRun ? "Safe to proceed. No data will be deleted." : "WARNING: This will permanently delete records from Dataverse."),
                $"Confirm {modeText}",
                MessageBoxButtons.YesNo,
                config.IsDryRun ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            btnExecutePurge.Enabled = false;
            txtPurgeLog.Clear();
            txtPurgeLog.AppendText($"[{DateTime.Now:HH:mm:ss}] Starting {modeText}...\r\n");
            progressBar.Visible = true;
            progressBar.Value = 0;

            WorkAsync(new WorkAsyncInfo
            {
                Message = $"Executing {modeText}...",
                Work = (worker, args) =>
                {
                    var engine = new ArchivalPurgeEngine(Service);
                    var purgeResult = engine.ExecutePurge(
                        config: config,
                        progressCallback: (pct, msg) => worker.ReportProgress(pct, msg),
                        cancelCheck: () => _isCanceling);
                    args.Result = purgeResult;
                },
                ProgressChanged = (args) =>
                {
                    progressBar.Value = Math.Min(100, Math.Max(0, args.ProgressPercentage));
                    if (args.UserState is string msg)
                    {
                        lblStatus.Text = msg;
                        txtPurgeLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {msg}\r\n");
                    }
                },
                PostWorkCallBack = (args) =>
                {
                    btnExecutePurge.Enabled = true;
                    progressBar.Visible = false;

                    if (args.Error != null)
                    {
                        txtPurgeLog.AppendText($"[{DateTime.Now:HH:mm:ss}] ERROR: {args.Error.Message}\r\n");
                        MessageBox.Show("Purge failed: " + args.Error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (args.Result is PurgeResult purgeResult)
                    {
                        txtPurgeLog.AppendText("--------------------------------------------------\r\n");
                        txtPurgeLog.AppendText($"Execution Completed in: {(purgeResult.EndTime - purgeResult.StartTime).TotalSeconds:F1} seconds\r\n");
                        txtPurgeLog.AppendText($"Total Records Evaluated: {purgeResult.TotalRecordsEvaluated:N0}\r\n");
                        txtPurgeLog.AppendText($"Total Records Purged: {purgeResult.TotalRecordsPurged:N0}\r\n");
                        txtPurgeLog.AppendText($"Total Records Archived: {purgeResult.TotalRecordsArchived:N0}\r\n");
                        txtPurgeLog.AppendText($"Total Storage Freed: {purgeResult.TotalMBFreed:F2} MB ({purgeResult.TotalGBFreed:F3} GB)\r\n");
                        txtPurgeLog.AppendText($"Estimated Monthly Savings: ${purgeResult.EstimatedMonthlySavingsUsd:N2}/mo\r\n");

                        if (purgeResult.ArchivedFilePaths.Count > 0)
                        {
                            txtPurgeLog.AppendText($"Archived artifacts saved to: {purgeResult.ArchivedFilePaths.FirstOrDefault()}\r\n");
                        }

                        if (purgeResult.Errors.Count > 0)
                        {
                            txtPurgeLog.AppendText($"Errors encountered ({purgeResult.Errors.Count}):\r\n");
                            foreach (var err in purgeResult.Errors.Take(10))
                            {
                                txtPurgeLog.AppendText($"  * {err}\r\n");
                            }
                        }

                        MessageBox.Show(
                            $"{modeText} Complete!\n\n" +
                            $"Records Processed: {purgeResult.TotalRecordsPurged:N0}\n" +
                            $"Storage Freed: {purgeResult.TotalMBFreed:F2} MB\n" +
                            $"Estimated Monthly Savings: ${purgeResult.EstimatedMonthlySavingsUsd:N2}/month",
                            "Operation Finished",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
            });
        }

        #endregion

        #region Export & Sponsor Actions

        private void btnExportHtml_Click(object sender, EventArgs e)
        {
            if (_currentResult == null)
            {
                MessageBox.Show("Please run a Storage Audit first before exporting an Executive Report.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "HTML Report (*.html)|*.html";
                sfd.FileName = $"Dataverse_Storage_Cost_Report_{DateTime.UtcNow:yyyyMMdd}.html";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    CsvExporter.ExportExecutiveHtmlReport(_currentResult, sfd.FileName);
                    if (MessageBox.Show("Report exported successfully! Would you like to view it now?", "Export Complete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                    }
                }
            }
        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            if (_currentResult == null)
            {
                MessageBox.Show("Please run a Storage Audit first before exporting CSV data.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV File (*.csv)|*.csv";
                sfd.FileName = $"Dataverse_Storage_Breakdown_{DateTime.UtcNow:yyyyMMdd}.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    CsvExporter.ExportTableBreakdownToCsv(_currentResult, sfd.FileName);
                    MessageBox.Show("CSV data exported successfully to:\n" + sfd.FileName, "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnLinkedIn_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "https://www.linkedin.com/in/apoorv-gupta-298825185/",
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open LinkedIn profile: " + ex.Message, "LinkedIn", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSponsor_Click(object sender, EventArgs e)
        {
            SponsorHelper.OpenSponsorLink();
        }

        #endregion
    }
}
