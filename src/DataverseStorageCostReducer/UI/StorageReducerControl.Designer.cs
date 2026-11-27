namespace DataverseStorageCostReducer.UI
{
    partial class StorageReducerControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.btnScan = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.btnExportHtml = new System.Windows.Forms.ToolStripButton();
            this.btnExportCsv = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.btnPurgeWizard = new System.Windows.Forms.ToolStripButton();
            this.btnCancel = new System.Windows.Forms.ToolStripButton();
            this.btnLinkedIn = new System.Windows.Forms.ToolStripButton();
            this.btnSponsor = new System.Windows.Forms.ToolStripButton();
            this.pnlCards = new System.Windows.Forms.Panel();
            this.pnlCardStorage = new System.Windows.Forms.Panel();
            this.lblCardStorageVal = new System.Windows.Forms.Label();
            this.lblCardStorageTitle = new System.Windows.Forms.Label();
            this.pnlCardBill = new System.Windows.Forms.Panel();
            this.lblCardBillVal = new System.Windows.Forms.Label();
            this.lblCardBillTitle = new System.Windows.Forms.Label();
            this.pnlCardSavings = new System.Windows.Forms.Panel();
            this.lblCardSavingsVal = new System.Windows.Forms.Label();
            this.lblCardSavingsTitle = new System.Windows.Forms.Label();
            this.pnlCardDrivers = new System.Windows.Forms.Panel();
            this.lblCardDriversVal = new System.Windows.Forms.Label();
            this.lblCardDriversTitle = new System.Windows.Forms.Label();
            this.tabControlMain = new System.Windows.Forms.TabControl();
            this.tabDashboard = new System.Windows.Forms.TabPage();
            this.storageTierVisualizer1 = new DataverseStorageCostReducer.UI.StorageTierVisualizer();
            this.tabTables = new System.Windows.Forms.TabPage();
            this.pnlTableFilter = new System.Windows.Forms.Panel();
            this.chkParetoOnly = new System.Windows.Forms.CheckBox();
            this.txtSearchTable = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.dgvTables = new System.Windows.Forms.DataGridView();
            this.tabAuditPolicies = new System.Windows.Forms.TabPage();
            this.pnlAuditPolicyActions = new System.Windows.Forms.Panel();
            this.btnLoadAuditPolicies = new System.Windows.Forms.Button();
            this.btnDisableSelectedAudit = new System.Windows.Forms.Button();
            this.btnDisableHighChurn = new System.Windows.Forms.Button();
            this.txtSearchAuditPolicies = new System.Windows.Forms.TextBox();
            this.lblSearchAudit = new System.Windows.Forms.Label();
            this.dgvAuditPolicies = new System.Windows.Forms.DataGridView();
            this.tabBulkDelete = new System.Windows.Forms.TabPage();
            this.pnlBulkDeletePresets = new System.Windows.Forms.Panel();
            this.lblBulkPresets = new System.Windows.Forms.Label();
            this.btnQuickScheduleCompletedJobs = new System.Windows.Forms.Button();
            this.btnQuickScheduleFailedJobs = new System.Windows.Forms.Button();
            this.btnQuickSchedulePluginLogs = new System.Windows.Forms.Button();
            this.btnQuickScheduleAttachments = new System.Windows.Forms.Button();
            this.btnRefreshBulkJobs = new System.Windows.Forms.Button();
            this.dgvBulkDeleteJobs = new System.Windows.Forms.DataGridView();
            this.tabPoa = new System.Windows.Forms.TabPage();
            this.pnlPoaHeader = new System.Windows.Forms.Panel();
            this.lblPoaTotalVal = new System.Windows.Forms.Label();
            this.lblPoaDisabledCountVal = new System.Windows.Forms.Label();
            this.lblPoaSharesVal = new System.Windows.Forms.Label();
            this.btnScanPoa = new System.Windows.Forms.Button();
            this.btnCleanDisabledUserShares = new System.Windows.Forms.Button();
            this.splitContainerPoa = new System.Windows.Forms.SplitContainer();
            this.dgvPoaDisabledUsers = new System.Windows.Forms.DataGridView();
            this.dgvPoaEntities = new System.Windows.Forms.DataGridView();
            this.tabAttachments = new System.Windows.Forms.TabPage();
            this.dgvAttachments = new System.Windows.Forms.DataGridView();
            this.tabAudit = new System.Windows.Forms.TabPage();
            this.pnlAuditActions = new System.Windows.Forms.Panel();
            this.btnDeleteOldestPartition = new System.Windows.Forms.Button();
            this.lblAuditNote = new System.Windows.Forms.Label();
            this.dgvAudit = new System.Windows.Forms.DataGridView();
            this.tabAsync = new System.Windows.Forms.TabPage();
            this.dgvAsync = new System.Windows.Forms.DataGridView();
            this.tabPurge = new System.Windows.Forms.TabPage();
            this.pnlPurgeContainer = new System.Windows.Forms.Panel();
            this.grpAzureBlob = new System.Windows.Forms.GroupBox();
            this.lblAzureAccount = new System.Windows.Forms.Label();
            this.txtAzureAccount = new System.Windows.Forms.TextBox();
            this.lblAzureContainer = new System.Windows.Forms.Label();
            this.txtAzureContainer = new System.Windows.Forms.TextBox();
            this.lblAzureSasToken = new System.Windows.Forms.Label();
            this.txtAzureSasToken = new System.Windows.Forms.TextBox();
            this.btnGenerateAzCopyScript = new System.Windows.Forms.Button();
            this.btnExecutePurge = new System.Windows.Forms.Button();
            this.txtPurgeLog = new System.Windows.Forms.TextBox();
            this.chkDryRun = new System.Windows.Forms.CheckBox();
            this.chkArchiveBeforePurge = new System.Windows.Forms.CheckBox();
            this.btnBrowseArchive = new System.Windows.Forms.Button();
            this.txtArchivePath = new System.Windows.Forms.TextBox();
            this.lblArchivePath = new System.Windows.Forms.Label();
            this.grpPurgeRules = new System.Windows.Forms.GroupBox();
            this.chkPluginTraceExceptionsOnly = new System.Windows.Forms.CheckBox();
            this.chkPurgePluginTraceLogs = new System.Windows.Forms.CheckBox();
            this.chkPurgeCanceledAsync = new System.Windows.Forms.CheckBox();
            this.chkPurgeFailedAsync = new System.Windows.Forms.CheckBox();
            this.chkPurgeCompletedWorkflows = new System.Windows.Forms.CheckBox();
            this.chkPurgeNotes = new System.Windows.Forms.CheckBox();
            this.chkPurgeEmailAttachments = new System.Windows.Forms.CheckBox();
            this.numOlderThanDays = new System.Windows.Forms.NumericUpDown();
            this.lblDays = new System.Windows.Forms.Label();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.progressBar = new System.Windows.Forms.ToolStripProgressBar();
            this.toolStrip1.SuspendLayout();
            this.pnlCards.SuspendLayout();
            this.pnlCardStorage.SuspendLayout();
            this.pnlCardBill.SuspendLayout();
            this.pnlCardSavings.SuspendLayout();
            this.pnlCardDrivers.SuspendLayout();
            this.tabControlMain.SuspendLayout();
            this.tabDashboard.SuspendLayout();
            this.tabTables.SuspendLayout();
            this.pnlTableFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTables)).BeginInit();
            this.tabAuditPolicies.SuspendLayout();
            this.pnlAuditPolicyActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuditPolicies)).BeginInit();
            this.tabBulkDelete.SuspendLayout();
            this.pnlBulkDeletePresets.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBulkDeleteJobs)).BeginInit();
            this.tabPoa.SuspendLayout();
            this.pnlPoaHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerPoa)).BeginInit();
            this.splitContainerPoa.Panel1.SuspendLayout();
            this.splitContainerPoa.Panel2.SuspendLayout();
            this.splitContainerPoa.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPoaDisabledUsers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPoaEntities)).BeginInit();
            this.tabAttachments.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAttachments)).BeginInit();
            this.tabAudit.SuspendLayout();
            this.pnlAuditActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAudit)).BeginInit();
            this.tabAsync.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAsync)).BeginInit();
            this.tabPurge.SuspendLayout();
            this.pnlPurgeContainer.SuspendLayout();
            this.grpAzureBlob.SuspendLayout();
            this.grpPurgeRules.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numOlderThanDays)).BeginInit();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.BackColor = System.Drawing.Color.White;
            this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnScan,
            this.toolStripSeparator1,
            this.btnExportHtml,
            this.btnExportCsv,
            this.toolStripSeparator2,
            this.btnPurgeWizard,
            this.btnCancel,
            this.btnLinkedIn,
            this.btnSponsor});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.toolStrip1.Size = new System.Drawing.Size(1160, 41);
            this.toolStrip1.TabIndex = 0;
            // 
            // btnScan
            // 
            this.btnScan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnScan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnScan.Image = null;
            this.btnScan.Name = "btnScan";
            this.btnScan.Size = new System.Drawing.Size(160, 28);
            this.btnScan.Text = "▶  Calculate Footprint";
            this.btnScan.Click += new System.EventHandler(this.btnScan_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 31);
            // 
            // btnExportHtml
            // 
            this.btnExportHtml.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnExportHtml.Name = "btnExportHtml";
            this.btnExportHtml.Size = new System.Drawing.Size(175, 28);
            this.btnExportHtml.Text = "📊  Executive Report (HTML)";
            this.btnExportHtml.Click += new System.EventHandler(this.btnExportHtml_Click);
            // 
            // btnExportCsv
            // 
            this.btnExportCsv.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnExportCsv.Name = "btnExportCsv";
            this.btnExportCsv.Size = new System.Drawing.Size(140, 28);
            this.btnExportCsv.Text = "📁  Export CSV Data";
            this.btnExportCsv.Click += new System.EventHandler(this.btnExportCsv_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 31);
            // 
            // btnPurgeWizard
            // 
            this.btnPurgeWizard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.btnPurgeWizard.Name = "btnPurgeWizard";
            this.btnPurgeWizard.Size = new System.Drawing.Size(165, 28);
            this.btnPurgeWizard.Text = "🧹  Purge & Archive Studio";
            this.btnPurgeWizard.Click += new System.EventHandler(this.btnPurgeWizard_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.btnCancel.Enabled = false;
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(66, 28);
            this.btnCancel.Text = "⏹ Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnLinkedIn
            // 
            this.btnLinkedIn.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.btnLinkedIn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLinkedIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(102)))), ((int)(((byte)(194)))));
            this.btnLinkedIn.Name = "btnLinkedIn";
            this.btnLinkedIn.Size = new System.Drawing.Size(100, 28);
            this.btnLinkedIn.Text = "🔗 LinkedIn";
            this.btnLinkedIn.ToolTipText = "Connect with Apoorv Gupta on LinkedIn (https://www.linkedin.com/in/apoorv-gupta-298825185/)";
            this.btnLinkedIn.Click += new System.EventHandler(this.btnLinkedIn_Click);
            // 
            // btnSponsor
            // 
            this.btnSponsor.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.btnSponsor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSponsor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(39)))), ((int)(((byte)(119)))));
            this.btnSponsor.Name = "btnSponsor";
            this.btnSponsor.Size = new System.Drawing.Size(155, 28);
            this.btnSponsor.Text = "❤ Sponsor / Pro";
            this.btnSponsor.ToolTipText = "Support developer on GitHub Sponsors & unlock Pro capabilities";
            this.btnSponsor.Click += new System.EventHandler(this.btnSponsor_Click);
            // 
            // pnlCards
            // 
            this.pnlCards.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlCards.Controls.Add(this.pnlCardStorage);
            this.pnlCards.Controls.Add(this.pnlCardBill);
            this.pnlCards.Controls.Add(this.pnlCardSavings);
            this.pnlCards.Controls.Add(this.pnlCardDrivers);
            this.pnlCards.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCards.Location = new System.Drawing.Point(0, 41);
            this.pnlCards.Name = "pnlCards";
            this.pnlCards.Padding = new System.Windows.Forms.Padding(12);
            this.pnlCards.Size = new System.Drawing.Size(1160, 95);
            this.pnlCards.TabIndex = 1;
            // 
            // pnlCardStorage
            // 
            this.pnlCardStorage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.pnlCardStorage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardStorage.Controls.Add(this.lblCardStorageVal);
            this.pnlCardStorage.Controls.Add(this.lblCardStorageTitle);
            this.pnlCardStorage.Location = new System.Drawing.Point(12, 12);
            this.pnlCardStorage.Name = "pnlCardStorage";
            this.pnlCardStorage.Padding = new System.Windows.Forms.Padding(10);
            this.pnlCardStorage.Size = new System.Drawing.Size(260, 70);
            this.pnlCardStorage.TabIndex = 1;
            // 
            // lblCardStorageVal
            // 
            this.lblCardStorageVal.AutoSize = true;
            this.lblCardStorageVal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblCardStorageVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.lblCardStorageVal.Location = new System.Drawing.Point(8, 28);
            this.lblCardStorageVal.Name = "lblCardStorageVal";
            this.lblCardStorageVal.Size = new System.Drawing.Size(113, 37);
            this.lblCardStorageVal.TabIndex = 1;
            this.lblCardStorageVal.Text = "0.00 GB";
            // 
            // lblCardStorageTitle
            // 
            this.lblCardStorageTitle.AutoSize = true;
            this.lblCardStorageTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblCardStorageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(175)))));
            this.lblCardStorageTitle.Location = new System.Drawing.Point(8, 8);
            this.lblCardStorageTitle.Name = "lblCardStorageTitle";
            this.lblCardStorageTitle.Size = new System.Drawing.Size(176, 19);
            this.lblCardStorageTitle.TabIndex = 0;
            this.lblCardStorageTitle.Text = "TOTAL STORAGE USAGE";
            // 
            // pnlCardBill
            // 
            this.pnlCardBill.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.pnlCardBill.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardBill.Controls.Add(this.lblCardBillVal);
            this.pnlCardBill.Controls.Add(this.lblCardBillTitle);
            this.pnlCardBill.Location = new System.Drawing.Point(286, 12);
            this.pnlCardBill.Name = "pnlCardBill";
            this.pnlCardBill.Padding = new System.Windows.Forms.Padding(10);
            this.pnlCardBill.Size = new System.Drawing.Size(260, 70);
            this.pnlCardBill.TabIndex = 2;
            // 
            // lblCardBillVal
            // 
            this.lblCardBillVal.AutoSize = true;
            this.lblCardBillVal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblCardBillVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(40)))), ((int)(((byte)(217)))));
            this.lblCardBillVal.Location = new System.Drawing.Point(8, 28);
            this.lblCardBillVal.Name = "lblCardBillVal";
            this.lblCardBillVal.Size = new System.Drawing.Size(89, 37);
            this.lblCardBillVal.TabIndex = 1;
            this.lblCardBillVal.Text = "$0.00";
            // 
            // lblCardBillTitle
            // 
            this.lblCardBillTitle.AutoSize = true;
            this.lblCardBillTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblCardBillTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(33)))), ((int)(((byte)(182)))));
            this.lblCardBillTitle.Location = new System.Drawing.Point(8, 8);
            this.lblCardBillTitle.Name = "lblCardBillTitle";
            this.lblCardBillTitle.Size = new System.Drawing.Size(183, 19);
            this.lblCardBillTitle.TabIndex = 0;
            this.lblCardBillTitle.Text = "EST. MONTHLY RUN-RATE";
            // 
            // pnlCardSavings
            // 
            this.pnlCardSavings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.pnlCardSavings.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardSavings.Controls.Add(this.lblCardSavingsVal);
            this.pnlCardSavings.Controls.Add(this.lblCardSavingsTitle);
            this.pnlCardSavings.Location = new System.Drawing.Point(560, 12);
            this.pnlCardSavings.Name = "pnlCardSavings";
            this.pnlCardSavings.Padding = new System.Windows.Forms.Padding(10);
            this.pnlCardSavings.Size = new System.Drawing.Size(260, 70);
            this.pnlCardSavings.TabIndex = 3;
            // 
            // lblCardSavingsVal
            // 
            this.lblCardSavingsVal.AutoSize = true;
            this.lblCardSavingsVal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblCardSavingsVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.lblCardSavingsVal.Location = new System.Drawing.Point(8, 28);
            this.lblCardSavingsVal.Name = "lblCardSavingsVal";
            this.lblCardSavingsVal.Size = new System.Drawing.Size(89, 37);
            this.lblCardSavingsVal.TabIndex = 1;
            this.lblCardSavingsVal.Text = "$0.00";
            // 
            // lblCardSavingsTitle
            // 
            this.lblCardSavingsTitle.AutoSize = true;
            this.lblCardSavingsTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblCardSavingsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(95)))), ((int)(((byte)(70)))));
            this.lblCardSavingsTitle.Location = new System.Drawing.Point(8, 8);
            this.lblCardSavingsTitle.Name = "lblCardSavingsTitle";
            this.lblCardSavingsTitle.Size = new System.Drawing.Size(193, 19);
            this.lblCardSavingsTitle.TabIndex = 0;
            this.lblCardSavingsTitle.Text = "POTENTIAL MO. SAVINGS";
            // 
            // pnlCardDrivers
            // 
            this.pnlCardDrivers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(252)))), ((int)(((byte)(232)))));
            this.pnlCardDrivers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardDrivers.Controls.Add(this.lblCardDriversVal);
            this.pnlCardDrivers.Controls.Add(this.lblCardDriversTitle);
            this.pnlCardDrivers.Location = new System.Drawing.Point(834, 12);
            this.pnlCardDrivers.Name = "pnlCardDrivers";
            this.pnlCardDrivers.Padding = new System.Windows.Forms.Padding(10);
            this.pnlCardDrivers.Size = new System.Drawing.Size(260, 70);
            this.pnlCardDrivers.TabIndex = 4;
            // 
            // lblCardDriversVal
            // 
            this.lblCardDriversVal.AutoSize = true;
            this.lblCardDriversVal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblCardDriversVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(83)))), ((int)(((byte)(9)))));
            this.lblCardDriversVal.Location = new System.Drawing.Point(8, 28);
            this.lblCardDriversVal.Name = "lblCardDriversVal";
            this.lblCardDriversVal.Size = new System.Drawing.Size(32, 37);
            this.lblCardDriversVal.TabIndex = 1;
            this.lblCardDriversVal.Text = "0";
            // 
            // lblCardDriversTitle
            // 
            this.lblCardDriversTitle.AutoSize = true;
            this.lblCardDriversTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblCardDriversTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(64)))), ((int)(((byte)(14)))));
            this.lblCardDriversTitle.Location = new System.Drawing.Point(8, 8);
            this.lblCardDriversTitle.Name = "lblCardDriversTitle";
            this.lblCardDriversTitle.Size = new System.Drawing.Size(189, 19);
            this.lblCardDriversTitle.TabIndex = 0;
            this.lblCardDriversTitle.Text = "TOP 80% COST DRIVERS";
            // 
            // tabControlMain
            // 
            this.tabControlMain.Controls.Add(this.tabDashboard);
            this.tabControlMain.Controls.Add(this.tabTables);
            this.tabControlMain.Controls.Add(this.tabAuditPolicies);
            this.tabControlMain.Controls.Add(this.tabBulkDelete);
            this.tabControlMain.Controls.Add(this.tabPoa);
            this.tabControlMain.Controls.Add(this.tabAttachments);
            this.tabControlMain.Controls.Add(this.tabAudit);
            this.tabControlMain.Controls.Add(this.tabAsync);
            this.tabControlMain.Controls.Add(this.tabPurge);
            this.tabControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlMain.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tabControlMain.Location = new System.Drawing.Point(0, 136);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(1160, 524);
            this.tabControlMain.TabIndex = 2;
            // 
            // tabDashboard
            // 
            this.tabDashboard.Controls.Add(this.storageTierVisualizer1);
            this.tabDashboard.Location = new System.Drawing.Point(4, 29);
            this.tabDashboard.Name = "tabDashboard";
            this.tabDashboard.Padding = new System.Windows.Forms.Padding(3);
            this.tabDashboard.Size = new System.Drawing.Size(1152, 491);
            this.tabDashboard.Text = "📊 Storage Tiers & ROI Simulator";
            this.tabDashboard.UseVisualStyleBackColor = true;
            // 
            // storageTierVisualizer1
            // 
            this.storageTierVisualizer1.BackColor = System.Drawing.Color.White;
            this.storageTierVisualizer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.storageTierVisualizer1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.storageTierVisualizer1.Location = new System.Drawing.Point(3, 3);
            this.storageTierVisualizer1.Name = "storageTierVisualizer1";
            this.storageTierVisualizer1.Size = new System.Drawing.Size(1146, 485);
            this.storageTierVisualizer1.TabIndex = 0;
            // 
            // tabTables
            // 
            this.tabTables.Controls.Add(this.dgvTables);
            this.tabTables.Controls.Add(this.pnlTableFilter);
            this.tabTables.Location = new System.Drawing.Point(4, 29);
            this.tabTables.Name = "tabTables";
            this.tabTables.Padding = new System.Windows.Forms.Padding(3);
            this.tabTables.Size = new System.Drawing.Size(1152, 491);
            this.tabTables.Text = "📋 Table Storage Breakdown (Pareto 80/20)";
            this.tabTables.UseVisualStyleBackColor = true;
            // 
            // pnlTableFilter
            // 
            this.pnlTableFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlTableFilter.Controls.Add(this.chkParetoOnly);
            this.pnlTableFilter.Controls.Add(this.txtSearchTable);
            this.pnlTableFilter.Controls.Add(this.lblSearch);
            this.pnlTableFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTableFilter.Location = new System.Drawing.Point(3, 3);
            this.pnlTableFilter.Name = "pnlTableFilter";
            this.pnlTableFilter.Size = new System.Drawing.Size(1146, 42);
            this.pnlTableFilter.TabIndex = 0;
            // 
            // chkParetoOnly
            // 
            this.chkParetoOnly.AutoSize = true;
            this.chkParetoOnly.Checked = true;
            this.chkParetoOnly.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkParetoOnly.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.chkParetoOnly.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(83)))), ((int)(((byte)(9)))));
            this.chkParetoOnly.Location = new System.Drawing.Point(380, 11);
            this.chkParetoOnly.Name = "chkParetoOnly";
            this.chkParetoOnly.Size = new System.Drawing.Size(306, 24);
            this.chkParetoOnly.TabIndex = 2;
            this.chkParetoOnly.Text = "⭐ Show Top 80% Cost Drivers Only";
            this.chkParetoOnly.UseVisualStyleBackColor = true;
            this.chkParetoOnly.CheckedChanged += new System.EventHandler(this.chkParetoOnly_CheckedChanged);
            // 
            // txtSearchTable
            // 
            this.txtSearchTable.Location = new System.Drawing.Point(110, 8);
            this.txtSearchTable.Name = "txtSearchTable";
            this.txtSearchTable.Size = new System.Drawing.Size(250, 27);
            this.txtSearchTable.TabIndex = 1;
            this.txtSearchTable.TextChanged += new System.EventHandler(this.txtSearchTable_TextChanged);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblSearch.Location = new System.Drawing.Point(10, 11);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(94, 20);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "Search Table:";
            // 
            // dgvTables
            // 
            this.dgvTables.AllowUserToAddRows = false;
            this.dgvTables.AllowUserToDeleteRows = false;
            this.dgvTables.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTables.BackgroundColor = System.Drawing.Color.White;
            this.dgvTables.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTables.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTables.Location = new System.Drawing.Point(3, 45);
            this.dgvTables.Name = "dgvTables";
            this.dgvTables.ReadOnly = true;
            this.dgvTables.RowHeadersVisible = false;
            this.dgvTables.RowHeadersWidth = 51;
            this.dgvTables.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTables.Size = new System.Drawing.Size(1146, 443);
            this.dgvTables.TabIndex = 1;
            // 
            // tabAuditPolicies
            // 
            this.tabAuditPolicies.Controls.Add(this.dgvAuditPolicies);
            this.tabAuditPolicies.Controls.Add(this.pnlAuditPolicyActions);
            this.tabAuditPolicies.Location = new System.Drawing.Point(4, 29);
            this.tabAuditPolicies.Name = "tabAuditPolicies";
            this.tabAuditPolicies.Padding = new System.Windows.Forms.Padding(3);
            this.tabAuditPolicies.Size = new System.Drawing.Size(1152, 491);
            this.tabAuditPolicies.Text = "🛡 Table & Column Audit Policies";
            this.tabAuditPolicies.UseVisualStyleBackColor = true;
            // 
            // pnlAuditPolicyActions
            // 
            this.pnlAuditPolicyActions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlAuditPolicyActions.Controls.Add(this.btnLoadAuditPolicies);
            this.pnlAuditPolicyActions.Controls.Add(this.btnDisableSelectedAudit);
            this.pnlAuditPolicyActions.Controls.Add(this.btnDisableHighChurn);
            this.pnlAuditPolicyActions.Controls.Add(this.txtSearchAuditPolicies);
            this.pnlAuditPolicyActions.Controls.Add(this.lblSearchAudit);
            this.pnlAuditPolicyActions.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAuditPolicyActions.Location = new System.Drawing.Point(3, 3);
            this.pnlAuditPolicyActions.Name = "pnlAuditPolicyActions";
            this.pnlAuditPolicyActions.Size = new System.Drawing.Size(1146, 46);
            this.pnlAuditPolicyActions.TabIndex = 0;
            // 
            // btnLoadAuditPolicies
            // 
            this.btnLoadAuditPolicies.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnLoadAuditPolicies.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadAuditPolicies.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLoadAuditPolicies.ForeColor = System.Drawing.Color.White;
            this.btnLoadAuditPolicies.Location = new System.Drawing.Point(10, 8);
            this.btnLoadAuditPolicies.Name = "btnLoadAuditPolicies";
            this.btnLoadAuditPolicies.Size = new System.Drawing.Size(160, 30);
            this.btnLoadAuditPolicies.TabIndex = 0;
            this.btnLoadAuditPolicies.Text = "▶ Scan Audit Policies";
            this.btnLoadAuditPolicies.UseVisualStyleBackColor = false;
            this.btnLoadAuditPolicies.Click += new System.EventHandler(this.btnLoadAuditPolicies_Click);
            // 
            // btnDisableSelectedAudit
            // 
            this.btnDisableSelectedAudit.BackColor = System.Drawing.Color.White;
            this.btnDisableSelectedAudit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDisableSelectedAudit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnDisableSelectedAudit.Location = new System.Drawing.Point(180, 8);
            this.btnDisableSelectedAudit.Name = "btnDisableSelectedAudit";
            this.btnDisableSelectedAudit.Size = new System.Drawing.Size(200, 30);
            this.btnDisableSelectedAudit.TabIndex = 1;
            this.btnDisableSelectedAudit.Text = "⊘ Disable Selected Table Audit";
            this.btnDisableSelectedAudit.UseVisualStyleBackColor = false;
            this.btnDisableSelectedAudit.Click += new System.EventHandler(this.btnDisableSelectedAudit_Click);
            // 
            // btnDisableHighChurn
            // 
            this.btnDisableHighChurn.BackColor = System.Drawing.Color.White;
            this.btnDisableHighChurn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDisableHighChurn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDisableHighChurn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(83)))), ((int)(((byte)(9)))));
            this.btnDisableHighChurn.Location = new System.Drawing.Point(390, 8);
            this.btnDisableHighChurn.Name = "btnDisableHighChurn";
            this.btnDisableHighChurn.Size = new System.Drawing.Size(240, 30);
            this.btnDisableHighChurn.TabIndex = 2;
            this.btnDisableHighChurn.Text = "⚡ Disable Noise / High-Churn";
            this.btnDisableHighChurn.UseVisualStyleBackColor = false;
            this.btnDisableHighChurn.Click += new System.EventHandler(this.btnDisableHighChurn_Click);
            // 
            // txtSearchAuditPolicies
            // 
            this.txtSearchAuditPolicies.Location = new System.Drawing.Point(710, 10);
            this.txtSearchAuditPolicies.Name = "txtSearchAuditPolicies";
            this.txtSearchAuditPolicies.Size = new System.Drawing.Size(200, 27);
            this.txtSearchAuditPolicies.TabIndex = 4;
            this.txtSearchAuditPolicies.TextChanged += new System.EventHandler(this.txtSearchAuditPolicies_TextChanged);
            // 
            // lblSearchAudit
            // 
            this.lblSearchAudit.AutoSize = true;
            this.lblSearchAudit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblSearchAudit.Location = new System.Drawing.Point(650, 13);
            this.lblSearchAudit.Name = "lblSearchAudit";
            this.lblSearchAudit.Size = new System.Drawing.Size(55, 20);
            this.lblSearchAudit.TabIndex = 3;
            this.lblSearchAudit.Text = "Search:";
            // 
            // dgvAuditPolicies
            // 
            this.dgvAuditPolicies.AllowUserToAddRows = false;
            this.dgvAuditPolicies.AllowUserToDeleteRows = false;
            this.dgvAuditPolicies.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAuditPolicies.BackgroundColor = System.Drawing.Color.White;
            this.dgvAuditPolicies.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAuditPolicies.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAuditPolicies.Location = new System.Drawing.Point(3, 49);
            this.dgvAuditPolicies.Name = "dgvAuditPolicies";
            this.dgvAuditPolicies.ReadOnly = true;
            this.dgvAuditPolicies.RowHeadersVisible = false;
            this.dgvAuditPolicies.RowHeadersWidth = 51;
            this.dgvAuditPolicies.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAuditPolicies.Size = new System.Drawing.Size(1146, 439);
            this.dgvAuditPolicies.TabIndex = 1;
            // 
            // tabBulkDelete
            // 
            this.tabBulkDelete.Controls.Add(this.dgvBulkDeleteJobs);
            this.tabBulkDelete.Controls.Add(this.pnlBulkDeletePresets);
            this.tabBulkDelete.Location = new System.Drawing.Point(4, 29);
            this.tabBulkDelete.Name = "tabBulkDelete";
            this.tabBulkDelete.Padding = new System.Windows.Forms.Padding(3);
            this.tabBulkDelete.Size = new System.Drawing.Size(1152, 491);
            this.tabBulkDelete.Text = "⏰ Native Bulk Delete Scheduler";
            this.tabBulkDelete.UseVisualStyleBackColor = true;
            // 
            // pnlBulkDeletePresets
            // 
            this.pnlBulkDeletePresets.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlBulkDeletePresets.Controls.Add(this.lblBulkPresets);
            this.pnlBulkDeletePresets.Controls.Add(this.btnQuickScheduleCompletedJobs);
            this.pnlBulkDeletePresets.Controls.Add(this.btnQuickScheduleFailedJobs);
            this.pnlBulkDeletePresets.Controls.Add(this.btnQuickSchedulePluginLogs);
            this.pnlBulkDeletePresets.Controls.Add(this.btnQuickScheduleAttachments);
            this.pnlBulkDeletePresets.Controls.Add(this.btnRefreshBulkJobs);
            this.pnlBulkDeletePresets.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBulkDeletePresets.Location = new System.Drawing.Point(3, 3);
            this.pnlBulkDeletePresets.Name = "pnlBulkDeletePresets";
            this.pnlBulkDeletePresets.Size = new System.Drawing.Size(1146, 75);
            this.pnlBulkDeletePresets.TabIndex = 0;
            // 
            // lblBulkPresets
            // 
            this.lblBulkPresets.AutoSize = true;
            this.lblBulkPresets.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBulkPresets.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblBulkPresets.Location = new System.Drawing.Point(10, 8);
            this.lblBulkPresets.Name = "lblBulkPresets";
            this.lblBulkPresets.Size = new System.Drawing.Size(356, 20);
            this.lblBulkPresets.TabIndex = 0;
            this.lblBulkPresets.Text = "1-Click Recurring Bulk Delete Provisions (Daily):";
            // 
            // btnQuickScheduleCompletedJobs
            // 
            this.btnQuickScheduleCompletedJobs.BackColor = System.Drawing.Color.White;
            this.btnQuickScheduleCompletedJobs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuickScheduleCompletedJobs.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnQuickScheduleCompletedJobs.Location = new System.Drawing.Point(10, 34);
            this.btnQuickScheduleCompletedJobs.Name = "btnQuickScheduleCompletedJobs";
            this.btnQuickScheduleCompletedJobs.Size = new System.Drawing.Size(200, 30);
            this.btnQuickScheduleCompletedJobs.TabIndex = 1;
            this.btnQuickScheduleCompletedJobs.Text = "+ Completed Jobs (>30d)";
            this.btnQuickScheduleCompletedJobs.UseVisualStyleBackColor = false;
            this.btnQuickScheduleCompletedJobs.Click += new System.EventHandler(this.btnQuickScheduleCompletedJobs_Click);
            // 
            // btnQuickScheduleFailedJobs
            // 
            this.btnQuickScheduleFailedJobs.BackColor = System.Drawing.Color.White;
            this.btnQuickScheduleFailedJobs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuickScheduleFailedJobs.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnQuickScheduleFailedJobs.Location = new System.Drawing.Point(220, 34);
            this.btnQuickScheduleFailedJobs.Name = "btnQuickScheduleFailedJobs";
            this.btnQuickScheduleFailedJobs.Size = new System.Drawing.Size(180, 30);
            this.btnQuickScheduleFailedJobs.TabIndex = 2;
            this.btnQuickScheduleFailedJobs.Text = "+ Failed Jobs (>60d)";
            this.btnQuickScheduleFailedJobs.UseVisualStyleBackColor = false;
            this.btnQuickScheduleFailedJobs.Click += new System.EventHandler(this.btnQuickScheduleFailedJobs_Click);
            // 
            // btnQuickSchedulePluginLogs
            // 
            this.btnQuickSchedulePluginLogs.BackColor = System.Drawing.Color.White;
            this.btnQuickSchedulePluginLogs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuickSchedulePluginLogs.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(83)))), ((int)(((byte)(9)))));
            this.btnQuickSchedulePluginLogs.Location = new System.Drawing.Point(410, 34);
            this.btnQuickSchedulePluginLogs.Name = "btnQuickSchedulePluginLogs";
            this.btnQuickSchedulePluginLogs.Size = new System.Drawing.Size(190, 30);
            this.btnQuickSchedulePluginLogs.TabIndex = 3;
            this.btnQuickSchedulePluginLogs.Text = "+ Plugin Logs (>14d)";
            this.btnQuickSchedulePluginLogs.UseVisualStyleBackColor = false;
            this.btnQuickSchedulePluginLogs.Click += new System.EventHandler(this.btnQuickSchedulePluginLogs_Click);
            // 
            // btnQuickScheduleAttachments
            // 
            this.btnQuickScheduleAttachments.BackColor = System.Drawing.Color.White;
            this.btnQuickScheduleAttachments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuickScheduleAttachments.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.btnQuickScheduleAttachments.Location = new System.Drawing.Point(610, 34);
            this.btnQuickScheduleAttachments.Name = "btnQuickScheduleAttachments";
            this.btnQuickScheduleAttachments.Size = new System.Drawing.Size(190, 30);
            this.btnQuickScheduleAttachments.TabIndex = 4;
            this.btnQuickScheduleAttachments.Text = "+ Old Notes (>365d)";
            this.btnQuickScheduleAttachments.UseVisualStyleBackColor = false;
            this.btnQuickScheduleAttachments.Click += new System.EventHandler(this.btnQuickScheduleAttachments_Click);
            // 
            // btnRefreshBulkJobs
            // 
            this.btnRefreshBulkJobs.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefreshBulkJobs.BackColor = System.Drawing.Color.White;
            this.btnRefreshBulkJobs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshBulkJobs.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnRefreshBulkJobs.Location = new System.Drawing.Point(980, 20);
            this.btnRefreshBulkJobs.Name = "btnRefreshBulkJobs";
            this.btnRefreshBulkJobs.Size = new System.Drawing.Size(150, 35);
            this.btnRefreshBulkJobs.TabIndex = 5;
            this.btnRefreshBulkJobs.Text = "🔄 Refresh Jobs";
            this.btnRefreshBulkJobs.UseVisualStyleBackColor = false;
            this.btnRefreshBulkJobs.Click += new System.EventHandler(this.btnRefreshBulkJobs_Click);
            // 
            // dgvBulkDeleteJobs
            // 
            this.dgvBulkDeleteJobs.AllowUserToAddRows = false;
            this.dgvBulkDeleteJobs.AllowUserToDeleteRows = false;
            this.dgvBulkDeleteJobs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBulkDeleteJobs.BackgroundColor = System.Drawing.Color.White;
            this.dgvBulkDeleteJobs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBulkDeleteJobs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBulkDeleteJobs.Location = new System.Drawing.Point(3, 78);
            this.dgvBulkDeleteJobs.Name = "dgvBulkDeleteJobs";
            this.dgvBulkDeleteJobs.ReadOnly = true;
            this.dgvBulkDeleteJobs.RowHeadersVisible = false;
            this.dgvBulkDeleteJobs.RowHeadersWidth = 51;
            this.dgvBulkDeleteJobs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBulkDeleteJobs.Size = new System.Drawing.Size(1146, 410);
            this.dgvBulkDeleteJobs.TabIndex = 1;
            // 
            // tabPoa
            // 
            this.tabPoa.Controls.Add(this.splitContainerPoa);
            this.tabPoa.Controls.Add(this.pnlPoaHeader);
            this.tabPoa.Location = new System.Drawing.Point(4, 29);
            this.tabPoa.Name = "tabPoa";
            this.tabPoa.Padding = new System.Windows.Forms.Padding(3);
            this.tabPoa.Size = new System.Drawing.Size(1152, 491);
            this.tabPoa.Text = "🔍 POA Share Bloat Inspector";
            this.tabPoa.UseVisualStyleBackColor = true;
            // 
            // pnlPoaHeader
            // 
            this.pnlPoaHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlPoaHeader.Controls.Add(this.btnScanPoa);
            this.pnlPoaHeader.Controls.Add(this.btnCleanDisabledUserShares);
            this.pnlPoaHeader.Controls.Add(this.lblPoaTotalVal);
            this.pnlPoaHeader.Controls.Add(this.lblPoaDisabledCountVal);
            this.pnlPoaHeader.Controls.Add(this.lblPoaSharesVal);
            this.pnlPoaHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPoaHeader.Location = new System.Drawing.Point(3, 3);
            this.pnlPoaHeader.Name = "pnlPoaHeader";
            this.pnlPoaHeader.Size = new System.Drawing.Size(1146, 50);
            this.pnlPoaHeader.TabIndex = 0;
            // 
            // btnScanPoa
            // 
            this.btnScanPoa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnScanPoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnScanPoa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnScanPoa.ForeColor = System.Drawing.Color.White;
            this.btnScanPoa.Location = new System.Drawing.Point(10, 10);
            this.btnScanPoa.Name = "btnScanPoa";
            this.btnScanPoa.Size = new System.Drawing.Size(180, 30);
            this.btnScanPoa.TabIndex = 0;
            this.btnScanPoa.Text = "▶ Audit POA Bloat";
            this.btnScanPoa.UseVisualStyleBackColor = false;
            this.btnScanPoa.Click += new System.EventHandler(this.btnScanPoa_Click);
            // 
            // btnCleanDisabledUserShares
            // 
            this.btnCleanDisabledUserShares.BackColor = System.Drawing.Color.White;
            this.btnCleanDisabledUserShares.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCleanDisabledUserShares.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCleanDisabledUserShares.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnCleanDisabledUserShares.Location = new System.Drawing.Point(200, 10);
            this.btnCleanDisabledUserShares.Name = "btnCleanDisabledUserShares";
            this.btnCleanDisabledUserShares.Size = new System.Drawing.Size(260, 30);
            this.btnCleanDisabledUserShares.TabIndex = 1;
            this.btnCleanDisabledUserShares.Text = "🧹 Purge Shares of Selected User";
            this.btnCleanDisabledUserShares.UseVisualStyleBackColor = false;
            this.btnCleanDisabledUserShares.Click += new System.EventHandler(this.btnCleanDisabledUserShares_Click);
            // 
            // lblPoaTotalVal
            // 
            this.lblPoaTotalVal.AutoSize = true;
            this.lblPoaTotalVal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPoaTotalVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblPoaTotalVal.Location = new System.Drawing.Point(480, 15);
            this.lblPoaTotalVal.Name = "lblPoaTotalVal";
            this.lblPoaTotalVal.Size = new System.Drawing.Size(142, 20);
            this.lblPoaTotalVal.TabIndex = 2;
            this.lblPoaTotalVal.Text = "Sampled Rows: 0";
            // 
            // lblPoaDisabledCountVal
            // 
            this.lblPoaDisabledCountVal.AutoSize = true;
            this.lblPoaDisabledCountVal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPoaDisabledCountVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(83)))), ((int)(((byte)(9)))));
            this.lblPoaDisabledCountVal.Location = new System.Drawing.Point(650, 15);
            this.lblPoaDisabledCountVal.Name = "lblPoaDisabledCountVal";
            this.lblPoaDisabledCountVal.Size = new System.Drawing.Size(176, 20);
            this.lblPoaDisabledCountVal.TabIndex = 3;
            this.lblPoaDisabledCountVal.Text = "Disabled Users: 0";
            // 
            // lblPoaSharesVal
            // 
            this.lblPoaSharesVal.AutoSize = true;
            this.lblPoaSharesVal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPoaSharesVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblPoaSharesVal.Location = new System.Drawing.Point(850, 15);
            this.lblPoaSharesVal.Name = "lblPoaSharesVal";
            this.lblPoaSharesVal.Size = new System.Drawing.Size(188, 20);
            this.lblPoaSharesVal.TabIndex = 4;
            this.lblPoaSharesVal.Text = "Orphan Shares to Purge: 0";
            // 
            // splitContainerPoa
            // 
            this.splitContainerPoa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerPoa.Location = new System.Drawing.Point(3, 53);
            this.splitContainerPoa.Name = "splitContainerPoa";
            // 
            // splitContainerPoa.Panel1
            // 
            this.splitContainerPoa.Panel1.Controls.Add(this.dgvPoaDisabledUsers);
            // 
            // splitContainerPoa.Panel2
            // 
            this.splitContainerPoa.Panel2.Controls.Add(this.dgvPoaEntities);
            this.splitContainerPoa.Size = new System.Drawing.Size(1146, 435);
            this.splitContainerPoa.SplitterDistance = 600;
            this.splitContainerPoa.TabIndex = 1;
            // 
            // dgvPoaDisabledUsers
            // 
            this.dgvPoaDisabledUsers.AllowUserToAddRows = false;
            this.dgvPoaDisabledUsers.AllowUserToDeleteRows = false;
            this.dgvPoaDisabledUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPoaDisabledUsers.BackgroundColor = System.Drawing.Color.White;
            this.dgvPoaDisabledUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPoaDisabledUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPoaDisabledUsers.Location = new System.Drawing.Point(0, 0);
            this.dgvPoaDisabledUsers.Name = "dgvPoaDisabledUsers";
            this.dgvPoaDisabledUsers.ReadOnly = true;
            this.dgvPoaDisabledUsers.RowHeadersVisible = false;
            this.dgvPoaDisabledUsers.RowHeadersWidth = 51;
            this.dgvPoaDisabledUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPoaDisabledUsers.Size = new System.Drawing.Size(600, 435);
            this.dgvPoaDisabledUsers.TabIndex = 0;
            // 
            // dgvPoaEntities
            // 
            this.dgvPoaEntities.AllowUserToAddRows = false;
            this.dgvPoaEntities.AllowUserToDeleteRows = false;
            this.dgvPoaEntities.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPoaEntities.BackgroundColor = System.Drawing.Color.White;
            this.dgvPoaEntities.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPoaEntities.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPoaEntities.Location = new System.Drawing.Point(0, 0);
            this.dgvPoaEntities.Name = "dgvPoaEntities";
            this.dgvPoaEntities.ReadOnly = true;
            this.dgvPoaEntities.RowHeadersVisible = false;
            this.dgvPoaEntities.RowHeadersWidth = 51;
            this.dgvPoaEntities.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPoaEntities.Size = new System.Drawing.Size(542, 435);
            this.dgvPoaEntities.TabIndex = 0;
            // 
            // tabAttachments
            // 
            this.tabAttachments.Controls.Add(this.dgvAttachments);
            this.tabAttachments.Location = new System.Drawing.Point(4, 29);
            this.tabAttachments.Name = "tabAttachments";
            this.tabAttachments.Padding = new System.Windows.Forms.Padding(3);
            this.tabAttachments.Size = new System.Drawing.Size(1152, 491);
            this.tabAttachments.Text = "📎 Attachments Breakdown";
            this.tabAttachments.UseVisualStyleBackColor = true;
            // 
            // dgvAttachments
            // 
            this.dgvAttachments.AllowUserToAddRows = false;
            this.dgvAttachments.AllowUserToDeleteRows = false;
            this.dgvAttachments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAttachments.BackgroundColor = System.Drawing.Color.White;
            this.dgvAttachments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAttachments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAttachments.Location = new System.Drawing.Point(3, 3);
            this.dgvAttachments.Name = "dgvAttachments";
            this.dgvAttachments.ReadOnly = true;
            this.dgvAttachments.RowHeadersVisible = false;
            this.dgvAttachments.RowHeadersWidth = 51;
            this.dgvAttachments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAttachments.Size = new System.Drawing.Size(1146, 485);
            this.dgvAttachments.TabIndex = 0;
            // 
            // tabAudit
            // 
            this.tabAudit.Controls.Add(this.dgvAudit);
            this.tabAudit.Controls.Add(this.pnlAuditActions);
            this.tabAudit.Location = new System.Drawing.Point(4, 29);
            this.tabAudit.Name = "tabAudit";
            this.tabAudit.Padding = new System.Windows.Forms.Padding(3);
            this.tabAudit.Size = new System.Drawing.Size(1152, 491);
            this.tabAudit.Text = "📜 Audit Log Partitions";
            this.tabAudit.UseVisualStyleBackColor = true;
            // 
            // pnlAuditActions
            // 
            this.pnlAuditActions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlAuditActions.Controls.Add(this.btnDeleteOldestPartition);
            this.pnlAuditActions.Controls.Add(this.lblAuditNote);
            this.pnlAuditActions.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAuditActions.Location = new System.Drawing.Point(3, 3);
            this.pnlAuditActions.Name = "pnlAuditActions";
            this.pnlAuditActions.Size = new System.Drawing.Size(1146, 46);
            this.pnlAuditActions.TabIndex = 0;
            // 
            // btnDeleteOldestPartition
            // 
            this.btnDeleteOldestPartition.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnDeleteOldestPartition.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteOldestPartition.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDeleteOldestPartition.ForeColor = System.Drawing.Color.White;
            this.btnDeleteOldestPartition.Location = new System.Drawing.Point(10, 8);
            this.btnDeleteOldestPartition.Name = "btnDeleteOldestPartition";
            this.btnDeleteOldestPartition.Size = new System.Drawing.Size(260, 30);
            this.btnDeleteOldestPartition.TabIndex = 0;
            this.btnDeleteOldestPartition.Text = "🗑 Delete Oldest Audit Partition";
            this.btnDeleteOldestPartition.UseVisualStyleBackColor = false;
            this.btnDeleteOldestPartition.Click += new System.EventHandler(this.btnDeleteOldestPartition_Click);
            // 
            // lblAuditNote
            // 
            this.lblAuditNote.AutoSize = true;
            this.lblAuditNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblAuditNote.Location = new System.Drawing.Point(285, 13);
            this.lblAuditNote.Name = "lblAuditNote";
            this.lblAuditNote.Size = new System.Drawing.Size(560, 20);
            this.lblAuditNote.TabIndex = 1;
            this.lblAuditNote.Text = "Note: Dataverse audit logs are stored in quarterly partitions. Active partition i" +
    "s locked.";
            // 
            // dgvAudit
            // 
            this.dgvAudit.AllowUserToAddRows = false;
            this.dgvAudit.AllowUserToDeleteRows = false;
            this.dgvAudit.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAudit.BackgroundColor = System.Drawing.Color.White;
            this.dgvAudit.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAudit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAudit.Location = new System.Drawing.Point(3, 49);
            this.dgvAudit.Name = "dgvAudit";
            this.dgvAudit.ReadOnly = true;
            this.dgvAudit.RowHeadersVisible = false;
            this.dgvAudit.RowHeadersWidth = 51;
            this.dgvAudit.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAudit.Size = new System.Drawing.Size(1146, 439);
            this.dgvAudit.TabIndex = 1;
            // 
            // tabAsync
            // 
            this.tabAsync.Controls.Add(this.dgvAsync);
            this.tabAsync.Location = new System.Drawing.Point(4, 29);
            this.tabAsync.Name = "tabAsync";
            this.tabAsync.Padding = new System.Windows.Forms.Padding(3);
            this.tabAsync.Size = new System.Drawing.Size(1152, 491);
            this.tabAsync.Text = "⚙ System Jobs Breakdown";
            this.tabAsync.UseVisualStyleBackColor = true;
            // 
            // dgvAsync
            // 
            this.dgvAsync.AllowUserToAddRows = false;
            this.dgvAsync.AllowUserToDeleteRows = false;
            this.dgvAsync.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAsync.BackgroundColor = System.Drawing.Color.White;
            this.dgvAsync.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAsync.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAsync.Location = new System.Drawing.Point(3, 3);
            this.dgvAsync.Name = "dgvAsync";
            this.dgvAsync.ReadOnly = true;
            this.dgvAsync.RowHeadersVisible = false;
            this.dgvAsync.RowHeadersWidth = 51;
            this.dgvAsync.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAsync.Size = new System.Drawing.Size(1146, 485);
            this.dgvAsync.TabIndex = 0;
            // 
            // tabPurge
            // 
            this.tabPurge.Controls.Add(this.pnlPurgeContainer);
            this.tabPurge.Location = new System.Drawing.Point(4, 29);
            this.tabPurge.Name = "tabPurge";
            this.tabPurge.Padding = new System.Windows.Forms.Padding(3);
            this.tabPurge.Size = new System.Drawing.Size(1152, 491);
            this.tabPurge.Text = "🧹 Purge & Archive Studio";
            this.tabPurge.UseVisualStyleBackColor = true;
            // 
            // pnlPurgeContainer
            // 
            this.pnlPurgeContainer.AutoScroll = true;
            this.pnlPurgeContainer.BackColor = System.Drawing.Color.White;
            this.pnlPurgeContainer.Controls.Add(this.grpAzureBlob);
            this.pnlPurgeContainer.Controls.Add(this.btnExecutePurge);
            this.pnlPurgeContainer.Controls.Add(this.txtPurgeLog);
            this.pnlPurgeContainer.Controls.Add(this.chkDryRun);
            this.pnlPurgeContainer.Controls.Add(this.chkArchiveBeforePurge);
            this.pnlPurgeContainer.Controls.Add(this.btnBrowseArchive);
            this.pnlPurgeContainer.Controls.Add(this.txtArchivePath);
            this.pnlPurgeContainer.Controls.Add(this.lblArchivePath);
            this.pnlPurgeContainer.Controls.Add(this.grpPurgeRules);
            this.pnlPurgeContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPurgeContainer.Location = new System.Drawing.Point(3, 3);
            this.pnlPurgeContainer.Name = "pnlPurgeContainer";
            this.pnlPurgeContainer.Padding = new System.Windows.Forms.Padding(15);
            this.pnlPurgeContainer.Size = new System.Drawing.Size(1146, 485);
            this.pnlPurgeContainer.TabIndex = 0;
            // 
            // grpAzureBlob
            // 
            this.grpAzureBlob.Controls.Add(this.btnGenerateAzCopyScript);
            this.grpAzureBlob.Controls.Add(this.txtAzureSasToken);
            this.grpAzureBlob.Controls.Add(this.lblAzureSasToken);
            this.grpAzureBlob.Controls.Add(this.txtAzureContainer);
            this.grpAzureBlob.Controls.Add(this.lblAzureContainer);
            this.grpAzureBlob.Controls.Add(this.txtAzureAccount);
            this.grpAzureBlob.Controls.Add(this.lblAzureAccount);
            this.grpAzureBlob.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpAzureBlob.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.grpAzureBlob.Location = new System.Drawing.Point(530, 15);
            this.grpAzureBlob.Name = "grpAzureBlob";
            this.grpAzureBlob.Size = new System.Drawing.Size(560, 190);
            this.grpAzureBlob.TabIndex = 8;
            this.grpAzureBlob.TabStop = false;
            this.grpAzureBlob.Text = "☁ Azure Blob Offloader & AzCopy Automation (99.8% Cost Cut)";
            // 
            // lblAzureAccount
            // 
            this.lblAzureAccount.AutoSize = true;
            this.lblAzureAccount.Font = new System.Drawing.Font("Segoe UI", 8.5f);
            this.lblAzureAccount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblAzureAccount.Location = new System.Drawing.Point(15, 30);
            this.lblAzureAccount.Name = "lblAzureAccount";
            this.lblAzureAccount.Size = new System.Drawing.Size(160, 20);
            this.lblAzureAccount.TabIndex = 0;
            this.lblAzureAccount.Text = "Storage Account Name:";
            // 
            // txtAzureAccount
            // 
            this.txtAzureAccount.Font = new System.Drawing.Font("Segoe UI", 8.5f);
            this.txtAzureAccount.Location = new System.Drawing.Point(180, 27);
            this.txtAzureAccount.Name = "txtAzureAccount";
            this.txtAzureAccount.Size = new System.Drawing.Size(360, 26);
            this.txtAzureAccount.TabIndex = 1;
            // 
            // lblAzureContainer
            // 
            this.lblAzureContainer.AutoSize = true;
            this.lblAzureContainer.Font = new System.Drawing.Font("Segoe UI", 8.5f);
            this.lblAzureContainer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblAzureContainer.Location = new System.Drawing.Point(15, 65);
            this.lblAzureContainer.Name = "lblAzureContainer";
            this.lblAzureContainer.Size = new System.Drawing.Size(120, 20);
            this.lblAzureContainer.TabIndex = 2;
            this.lblAzureContainer.Text = "Container Name:";
            // 
            // txtAzureContainer
            // 
            this.txtAzureContainer.Font = new System.Drawing.Font("Segoe UI", 8.5f);
            this.txtAzureContainer.Location = new System.Drawing.Point(180, 62);
            this.txtAzureContainer.Name = "txtAzureContainer";
            this.txtAzureContainer.Size = new System.Drawing.Size(360, 26);
            this.txtAzureContainer.TabIndex = 3;
            this.txtAzureContainer.Text = "dataverse-archive";
            // 
            // lblAzureSasToken
            // 
            this.lblAzureSasToken.AutoSize = true;
            this.lblAzureSasToken.Font = new System.Drawing.Font("Segoe UI", 8.5f);
            this.lblAzureSasToken.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblAzureSasToken.Location = new System.Drawing.Point(15, 100);
            this.lblAzureSasToken.Name = "lblAzureSasToken";
            this.lblAzureSasToken.Size = new System.Drawing.Size(130, 20);
            this.lblAzureSasToken.TabIndex = 4;
            this.lblAzureSasToken.Text = "SAS Token / Secret:";
            // 
            // txtAzureSasToken
            // 
            this.txtAzureSasToken.Font = new System.Drawing.Font("Segoe UI", 8.5f);
            this.txtAzureSasToken.Location = new System.Drawing.Point(180, 97);
            this.txtAzureSasToken.Name = "txtAzureSasToken";
            this.txtAzureSasToken.PasswordChar = '●';
            this.txtAzureSasToken.Size = new System.Drawing.Size(360, 26);
            this.txtAzureSasToken.TabIndex = 5;
            // 
            // btnGenerateAzCopyScript
            // 
            this.btnGenerateAzCopyScript.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.btnGenerateAzCopyScript.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerateAzCopyScript.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGenerateAzCopyScript.ForeColor = System.Drawing.Color.White;
            this.btnGenerateAzCopyScript.Location = new System.Drawing.Point(180, 138);
            this.btnGenerateAzCopyScript.Name = "btnGenerateAzCopyScript";
            this.btnGenerateAzCopyScript.Size = new System.Drawing.Size(360, 35);
            this.btnGenerateAzCopyScript.TabIndex = 6;
            this.btnGenerateAzCopyScript.Text = "⚡ Generate 1-Click AzCopy PowerShell Script";
            this.btnGenerateAzCopyScript.UseVisualStyleBackColor = false;
            this.btnGenerateAzCopyScript.Click += new System.EventHandler(this.btnGenerateAzCopyScript_Click);
            // 
            // btnExecutePurge
            // 
            this.btnExecutePurge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnExecutePurge.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExecutePurge.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExecutePurge.ForeColor = System.Drawing.Color.White;
            this.btnExecutePurge.Location = new System.Drawing.Point(20, 290);
            this.btnExecutePurge.Name = "btnExecutePurge";
            this.btnExecutePurge.Size = new System.Drawing.Size(360, 40);
            this.btnExecutePurge.TabIndex = 7;
            this.btnExecutePurge.Text = "🚀 Execute Safe Archival & Purge";
            this.btnExecutePurge.UseVisualStyleBackColor = false;
            this.btnExecutePurge.Click += new System.EventHandler(this.btnExecutePurge_Click);
            // 
            // txtPurgeLog
            // 
            this.txtPurgeLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPurgeLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtPurgeLog.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtPurgeLog.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtPurgeLog.Location = new System.Drawing.Point(20, 345);
            this.txtPurgeLog.Multiline = true;
            this.txtPurgeLog.Name = "txtPurgeLog";
            this.txtPurgeLog.ReadOnly = true;
            this.txtPurgeLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtPurgeLog.Size = new System.Drawing.Size(1070, 125);
            this.txtPurgeLog.TabIndex = 6;
            // 
            // chkDryRun
            // 
            this.chkDryRun.AutoSize = true;
            this.chkDryRun.Checked = true;
            this.chkDryRun.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkDryRun.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.chkDryRun.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(83)))), ((int)(((byte)(9)))));
            this.chkDryRun.Location = new System.Drawing.Point(400, 298);
            this.chkDryRun.Name = "chkDryRun";
            this.chkDryRun.Size = new System.Drawing.Size(360, 25);
            this.chkDryRun.TabIndex = 5;
            this.chkDryRun.Text = "🛡 Dry Run Simulation (No Deletions)";
            this.chkDryRun.UseVisualStyleBackColor = true;
            // 
            // chkArchiveBeforePurge
            // 
            this.chkArchiveBeforePurge.AutoSize = true;
            this.chkArchiveBeforePurge.Checked = true;
            this.chkArchiveBeforePurge.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkArchiveBeforePurge.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.chkArchiveBeforePurge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.chkArchiveBeforePurge.Location = new System.Drawing.Point(20, 218);
            this.chkArchiveBeforePurge.Name = "chkArchiveBeforePurge";
            this.chkArchiveBeforePurge.Size = new System.Drawing.Size(430, 24);
            this.chkArchiveBeforePurge.TabIndex = 4;
            this.chkArchiveBeforePurge.Text = "📦 Archive Attachments to Local Disk Before Purging";
            this.chkArchiveBeforePurge.UseVisualStyleBackColor = true;
            // 
            // btnBrowseArchive
            // 
            this.btnBrowseArchive.BackColor = System.Drawing.Color.White;
            this.btnBrowseArchive.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowseArchive.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnBrowseArchive.Location = new System.Drawing.Point(620, 248);
            this.btnBrowseArchive.Name = "btnBrowseArchive";
            this.btnBrowseArchive.Size = new System.Drawing.Size(90, 27);
            this.btnBrowseArchive.TabIndex = 3;
            this.btnBrowseArchive.Text = "Browse...";
            this.btnBrowseArchive.UseVisualStyleBackColor = false;
            this.btnBrowseArchive.Click += new System.EventHandler(this.btnBrowseArchive_Click);
            // 
            // txtArchivePath
            // 
            this.txtArchivePath.Location = new System.Drawing.Point(170, 248);
            this.txtArchivePath.Name = "txtArchivePath";
            this.txtArchivePath.Size = new System.Drawing.Size(440, 27);
            this.txtArchivePath.TabIndex = 2;
            // 
            // lblArchivePath
            // 
            this.lblArchivePath.AutoSize = true;
            this.lblArchivePath.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblArchivePath.Location = new System.Drawing.Point(20, 251);
            this.lblArchivePath.Name = "lblArchivePath";
            this.lblArchivePath.Size = new System.Drawing.Size(140, 20);
            this.lblArchivePath.TabIndex = 1;
            this.lblArchivePath.Text = "Archive Directory:";
            // 
            // grpPurgeRules
            // 
            this.grpPurgeRules.Controls.Add(this.chkPluginTraceExceptionsOnly);
            this.grpPurgeRules.Controls.Add(this.chkPurgePluginTraceLogs);
            this.grpPurgeRules.Controls.Add(this.chkPurgeCanceledAsync);
            this.grpPurgeRules.Controls.Add(this.chkPurgeFailedAsync);
            this.grpPurgeRules.Controls.Add(this.chkPurgeCompletedWorkflows);
            this.grpPurgeRules.Controls.Add(this.chkPurgeNotes);
            this.grpPurgeRules.Controls.Add(this.chkPurgeEmailAttachments);
            this.grpPurgeRules.Controls.Add(this.numOlderThanDays);
            this.grpPurgeRules.Controls.Add(this.lblDays);
            this.grpPurgeRules.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpPurgeRules.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.grpPurgeRules.Location = new System.Drawing.Point(15, 15);
            this.grpPurgeRules.Name = "grpPurgeRules";
            this.grpPurgeRules.Size = new System.Drawing.Size(490, 190);
            this.grpPurgeRules.TabIndex = 0;
            this.grpPurgeRules.TabStop = false;
            this.grpPurgeRules.Text = "Rules & Filters";
            // 
            // chkPluginTraceExceptionsOnly
            // 
            this.chkPluginTraceExceptionsOnly.AutoSize = true;
            this.chkPluginTraceExceptionsOnly.Checked = true;
            this.chkPluginTraceExceptionsOnly.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkPluginTraceExceptionsOnly.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.chkPluginTraceExceptionsOnly.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.chkPluginTraceExceptionsOnly.Location = new System.Drawing.Point(250, 150);
            this.chkPluginTraceExceptionsOnly.Name = "chkPluginTraceExceptionsOnly";
            this.chkPluginTraceExceptionsOnly.Size = new System.Drawing.Size(220, 24);
            this.chkPluginTraceExceptionsOnly.TabIndex = 8;
            this.chkPluginTraceExceptionsOnly.Text = "(Keep Exceptions / Errors)";
            this.chkPluginTraceExceptionsOnly.UseVisualStyleBackColor = true;
            // 
            // chkPurgePluginTraceLogs
            // 
            this.chkPurgePluginTraceLogs.AutoSize = true;
            this.chkPurgePluginTraceLogs.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.chkPurgePluginTraceLogs.Location = new System.Drawing.Point(15, 150);
            this.chkPurgePluginTraceLogs.Name = "chkPurgePluginTraceLogs";
            this.chkPurgePluginTraceLogs.Size = new System.Drawing.Size(200, 24);
            this.chkPurgePluginTraceLogs.TabIndex = 7;
            this.chkPurgePluginTraceLogs.Text = "Plugin Trace Logs (Log)";
            this.chkPurgePluginTraceLogs.UseVisualStyleBackColor = true;
            // 
            // chkPurgeCanceledAsync
            // 
            this.chkPurgeCanceledAsync.AutoSize = true;
            this.chkPurgeCanceledAsync.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.chkPurgeCanceledAsync.Location = new System.Drawing.Point(250, 120);
            this.chkPurgeCanceledAsync.Name = "chkPurgeCanceledAsync";
            this.chkPurgeCanceledAsync.Size = new System.Drawing.Size(165, 24);
            this.chkPurgeCanceledAsync.TabIndex = 6;
            this.chkPurgeCanceledAsync.Text = "Canceled Jobs (DB)";
            this.chkPurgeCanceledAsync.UseVisualStyleBackColor = true;
            // 
            // chkPurgeFailedAsync
            // 
            this.chkPurgeFailedAsync.AutoSize = true;
            this.chkPurgeFailedAsync.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.chkPurgeFailedAsync.Location = new System.Drawing.Point(15, 120);
            this.chkPurgeFailedAsync.Name = "chkPurgeFailedAsync";
            this.chkPurgeFailedAsync.Size = new System.Drawing.Size(144, 24);
            this.chkPurgeFailedAsync.TabIndex = 5;
            this.chkPurgeFailedAsync.Text = "Failed Jobs (DB)";
            this.chkPurgeFailedAsync.UseVisualStyleBackColor = true;
            // 
            // chkPurgeCompletedWorkflows
            // 
            this.chkPurgeCompletedWorkflows.AutoSize = true;
            this.chkPurgeCompletedWorkflows.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.chkPurgeCompletedWorkflows.Location = new System.Drawing.Point(250, 90);
            this.chkPurgeCompletedWorkflows.Name = "chkPurgeCompletedWorkflows";
            this.chkPurgeCompletedWorkflows.Size = new System.Drawing.Size(212, 24);
            this.chkPurgeCompletedWorkflows.TabIndex = 4;
            this.chkPurgeCompletedWorkflows.Text = "Completed Workflows (DB)";
            this.chkPurgeCompletedWorkflows.UseVisualStyleBackColor = true;
            // 
            // chkPurgeNotes
            // 
            this.chkPurgeNotes.AutoSize = true;
            this.chkPurgeNotes.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.chkPurgeNotes.Location = new System.Drawing.Point(15, 90);
            this.chkPurgeNotes.Name = "chkPurgeNotes";
            this.chkPurgeNotes.Size = new System.Drawing.Size(185, 24);
            this.chkPurgeNotes.TabIndex = 3;
            this.chkPurgeNotes.Text = "Note Attachments (File)";
            this.chkPurgeNotes.UseVisualStyleBackColor = true;
            // 
            // chkPurgeEmailAttachments
            // 
            this.chkPurgeEmailAttachments.AutoSize = true;
            this.chkPurgeEmailAttachments.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.chkPurgeEmailAttachments.Location = new System.Drawing.Point(15, 60);
            this.chkPurgeEmailAttachments.Name = "chkPurgeEmailAttachments";
            this.chkPurgeEmailAttachments.Size = new System.Drawing.Size(189, 24);
            this.chkPurgeEmailAttachments.TabIndex = 2;
            this.chkPurgeEmailAttachments.Text = "Email Attachments (File)";
            this.chkPurgeEmailAttachments.UseVisualStyleBackColor = true;
            // 
            // numOlderThanDays
            // 
            this.numOlderThanDays.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numOlderThanDays.Location = new System.Drawing.Point(170, 27);
            this.numOlderThanDays.Maximum = new decimal(new int[] {
            3650,
            0,
            0,
            0});
            this.numOlderThanDays.Minimum = new decimal(new int[] {
            7,
            0,
            0,
            0});
            this.numOlderThanDays.Name = "numOlderThanDays";
            this.numOlderThanDays.Size = new System.Drawing.Size(80, 27);
            this.numOlderThanDays.TabIndex = 1;
            this.numOlderThanDays.Value = new decimal(new int[] {
            365,
            0,
            0,
            0});
            // 
            // lblDays
            // 
            this.lblDays.AutoSize = true;
            this.lblDays.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDays.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblDays.Location = new System.Drawing.Point(15, 30);
            this.lblDays.Name = "lblDays";
            this.lblDays.Size = new System.Drawing.Size(148, 20);
            this.lblDays.TabIndex = 0;
            this.lblDays.Text = "Purge Older Than (d):";
            // 
            // statusStrip1
            // 
            this.statusStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus,
            this.progressBar});
            this.statusStrip1.Location = new System.Drawing.Point(0, 660);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(1, 0, 14, 0);
            this.statusStrip1.Size = new System.Drawing.Size(1160, 26);
            this.statusStrip1.TabIndex = 3;
            // 
            // lblStatus
            // 
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(945, 20);
            this.lblStatus.Spring = true;
            this.lblStatus.Text = "Ready. Connect to Dataverse to audit storage & reduce cloud costs.";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // progressBar
            // 
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(200, 18);
            this.progressBar.Visible = false;
            // 
            // StorageReducerControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.Controls.Add(this.tabControlMain);
            this.Controls.Add(this.pnlCards);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.statusStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "StorageReducerControl";
            this.Size = new System.Drawing.Size(1160, 686);
            this.Load += new System.EventHandler(this.StorageReducerControl_Load);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.pnlCards.ResumeLayout(false);
            this.pnlCardStorage.ResumeLayout(false);
            this.pnlCardStorage.PerformLayout();
            this.pnlCardBill.ResumeLayout(false);
            this.pnlCardBill.PerformLayout();
            this.pnlCardSavings.ResumeLayout(false);
            this.pnlCardSavings.PerformLayout();
            this.pnlCardDrivers.ResumeLayout(false);
            this.pnlCardDrivers.PerformLayout();
            this.tabControlMain.ResumeLayout(false);
            this.tabDashboard.ResumeLayout(false);
            this.tabTables.ResumeLayout(false);
            this.pnlTableFilter.ResumeLayout(false);
            this.pnlTableFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTables)).EndInit();
            this.tabAuditPolicies.ResumeLayout(false);
            this.pnlAuditPolicyActions.ResumeLayout(false);
            this.pnlAuditPolicyActions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuditPolicies)).EndInit();
            this.tabBulkDelete.ResumeLayout(false);
            this.pnlBulkDeletePresets.ResumeLayout(false);
            this.pnlBulkDeletePresets.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBulkDeleteJobs)).EndInit();
            this.tabPoa.ResumeLayout(false);
            this.pnlPoaHeader.ResumeLayout(false);
            this.pnlPoaHeader.PerformLayout();
            this.splitContainerPoa.Panel1.ResumeLayout(false);
            this.splitContainerPoa.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerPoa)).EndInit();
            this.splitContainerPoa.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPoaDisabledUsers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPoaEntities)).EndInit();
            this.tabAttachments.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAttachments)).EndInit();
            this.tabAudit.ResumeLayout(false);
            this.pnlAuditActions.ResumeLayout(false);
            this.pnlAuditActions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAudit)).EndInit();
            this.tabAsync.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAsync)).EndInit();
            this.tabPurge.ResumeLayout(false);
            this.pnlPurgeContainer.ResumeLayout(false);
            this.pnlPurgeContainer.PerformLayout();
            this.grpAzureBlob.ResumeLayout(false);
            this.grpAzureBlob.PerformLayout();
            this.grpPurgeRules.ResumeLayout(false);
            this.grpPurgeRules.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numOlderThanDays)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton btnScan;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton btnExportHtml;
        private System.Windows.Forms.ToolStripButton btnExportCsv;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton btnPurgeWizard;
        private System.Windows.Forms.ToolStripButton btnCancel;
        private System.Windows.Forms.ToolStripButton btnLinkedIn;
        private System.Windows.Forms.ToolStripButton btnSponsor;
        private System.Windows.Forms.Panel pnlCards;
        private System.Windows.Forms.Panel pnlCardSavings;
        private System.Windows.Forms.Label lblCardSavingsVal;
        private System.Windows.Forms.Label lblCardSavingsTitle;
        private System.Windows.Forms.Panel pnlCardBill;
        private System.Windows.Forms.Label lblCardBillVal;
        private System.Windows.Forms.Label lblCardBillTitle;
        private System.Windows.Forms.Panel pnlCardDrivers;
        private System.Windows.Forms.Label lblCardDriversVal;
        private System.Windows.Forms.Label lblCardDriversTitle;
        private System.Windows.Forms.Panel pnlCardStorage;
        private System.Windows.Forms.Label lblCardStorageVal;
        private System.Windows.Forms.Label lblCardStorageTitle;
        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabDashboard;
        private StorageTierVisualizer storageTierVisualizer1;
        private System.Windows.Forms.TabPage tabTables;
        private System.Windows.Forms.Panel pnlTableFilter;
        private System.Windows.Forms.CheckBox chkParetoOnly;
        private System.Windows.Forms.TextBox txtSearchTable;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.DataGridView dgvTables;
        private System.Windows.Forms.TabPage tabAuditPolicies;
        private System.Windows.Forms.Panel pnlAuditPolicyActions;
        private System.Windows.Forms.Button btnLoadAuditPolicies;
        private System.Windows.Forms.Button btnDisableSelectedAudit;
        private System.Windows.Forms.Button btnDisableHighChurn;
        private System.Windows.Forms.TextBox txtSearchAuditPolicies;
        private System.Windows.Forms.Label lblSearchAudit;
        private System.Windows.Forms.DataGridView dgvAuditPolicies;
        private System.Windows.Forms.TabPage tabBulkDelete;
        private System.Windows.Forms.Panel pnlBulkDeletePresets;
        private System.Windows.Forms.Label lblBulkPresets;
        private System.Windows.Forms.Button btnQuickScheduleCompletedJobs;
        private System.Windows.Forms.Button btnQuickScheduleFailedJobs;
        private System.Windows.Forms.Button btnQuickSchedulePluginLogs;
        private System.Windows.Forms.Button btnQuickScheduleAttachments;
        private System.Windows.Forms.Button btnRefreshBulkJobs;
        private System.Windows.Forms.DataGridView dgvBulkDeleteJobs;
        private System.Windows.Forms.TabPage tabPoa;
        private System.Windows.Forms.Panel pnlPoaHeader;
        private System.Windows.Forms.Button btnScanPoa;
        private System.Windows.Forms.Button btnCleanDisabledUserShares;
        private System.Windows.Forms.Label lblPoaTotalVal;
        private System.Windows.Forms.Label lblPoaDisabledCountVal;
        private System.Windows.Forms.Label lblPoaSharesVal;
        private System.Windows.Forms.SplitContainer splitContainerPoa;
        private System.Windows.Forms.DataGridView dgvPoaDisabledUsers;
        private System.Windows.Forms.DataGridView dgvPoaEntities;
        private System.Windows.Forms.TabPage tabAttachments;
        private System.Windows.Forms.DataGridView dgvAttachments;
        private System.Windows.Forms.TabPage tabAudit;
        private System.Windows.Forms.Panel pnlAuditActions;
        private System.Windows.Forms.Button btnDeleteOldestPartition;
        private System.Windows.Forms.Label lblAuditNote;
        private System.Windows.Forms.DataGridView dgvAudit;
        private System.Windows.Forms.TabPage tabAsync;
        private System.Windows.Forms.DataGridView dgvAsync;
        private System.Windows.Forms.TabPage tabPurge;
        private System.Windows.Forms.Panel pnlPurgeContainer;
        private System.Windows.Forms.GroupBox grpAzureBlob;
        private System.Windows.Forms.Label lblAzureAccount;
        private System.Windows.Forms.TextBox txtAzureAccount;
        private System.Windows.Forms.Label lblAzureContainer;
        private System.Windows.Forms.TextBox txtAzureContainer;
        private System.Windows.Forms.Label lblAzureSasToken;
        private System.Windows.Forms.TextBox txtAzureSasToken;
        private System.Windows.Forms.Button btnGenerateAzCopyScript;
        private System.Windows.Forms.Button btnExecutePurge;
        private System.Windows.Forms.TextBox txtPurgeLog;
        private System.Windows.Forms.CheckBox chkDryRun;
        private System.Windows.Forms.CheckBox chkArchiveBeforePurge;
        private System.Windows.Forms.Button btnBrowseArchive;
        private System.Windows.Forms.TextBox txtArchivePath;
        private System.Windows.Forms.Label lblArchivePath;
        private System.Windows.Forms.GroupBox grpPurgeRules;
        private System.Windows.Forms.CheckBox chkPluginTraceExceptionsOnly;
        private System.Windows.Forms.CheckBox chkPurgePluginTraceLogs;
        private System.Windows.Forms.CheckBox chkPurgeCanceledAsync;
        private System.Windows.Forms.CheckBox chkPurgeFailedAsync;
        private System.Windows.Forms.CheckBox chkPurgeCompletedWorkflows;
        private System.Windows.Forms.CheckBox chkPurgeNotes;
        private System.Windows.Forms.CheckBox chkPurgeEmailAttachments;
        private System.Windows.Forms.NumericUpDown numOlderThanDays;
        private System.Windows.Forms.Label lblDays;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolStripProgressBar progressBar;
    }
}
