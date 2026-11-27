# 💰 Dataverse Storage & Cost Reducer (XrmToolBox Plugin)

> **Cut your Microsoft Dataverse cloud bill by 20% to 60%** with a modern light-themed suite to audit storage bloat, identify Pareto 80/20 cost drivers, optimize audit policies, schedule native recurring bulk deletions, inspect POA share bloat, and offload attachments to Azure Blob Storage (99.8% cost cut).

---

## 🎯 The Problem
Microsoft Dataverse database capacity is one of the most expensive enterprise storage tiers in the cloud:
* **Database Storage:** ~$40 / GB / month
* **File Storage:** ~$10 / GB / month
* **Audit & Log Storage:** ~$10 / GB / month

Enterprises routinely receive surprise overage invoices of **$2,000 to $20,000+ per month** due to:
1. **Unchecked Email & Note Attachments (`activitymimeattachment`, `annotation`)**: Decades of huge PDFs, scan files, and zip attachments that no one accesses.
2. **Audit Log & Policy Bloat (`audit`)**: Unmanaged quarterly audit partitions and high-churn tables with excessive column audit enabled.
3. **AsyncOperationBase Table Bloat (`asyncoperation`)**: Millions of succeeded or canceled workflow instances where *"Delete completed workflow jobs"* was disabled.
4. **POA Table Explosion (`principalobjectaccess`)**: Cascading shares and orphaned shares granted to disabled or ex-employee users.
5. **Plugin Trace Log Accumulation (`plugintracelog`)**: Verbose log records consuming gigabytes of Database storage.
6. **Pareto 80/20 Rule**: In almost every organization, **20% of the tables generate 80% of the entire storage bill**.

---

## 🚀 Key Features in Version 1.1.0

### 1. 🎨 Modern Light Theme UI Redesign
- Redesigned with clean light pastel metrics, crisp readable data tables, and modern flat controls.
- Zero dark slate clutter—optimized for readability during enterprise architecture reviews and executive demos.

### 2. 📊 Storage Tier Visualizer & Interactive ROI Simulator
- Real-time proportional distribution chart comparing **Database ($40/GB)**, **File ($10/GB)**, and **Log ($10/GB)** tiers.
- Interactive **ROI Savings Slider (5% to 80%)**: Real-time projection of Monthly Savings ($), Annual Savings ($), and New Monthly Run Rate.

### 3. 🛡️ Table & Column Audit Policy Auditor (Stop Future Log Bloat)
- Scans Dataverse metadata for all tables and attributes with auditing enabled (`IsAuditEnabled = true`).
- Identifies **Critical High-Churn Noise Tables** (e.g. `plugintracelog`, `asyncoperation`, `workflowlog`) and tables with >30 audited attributes.
- **1-Click Actions**: Disable auditing on selected tables or bulk-disable auditing on all detected noise tables.

### 4. ⏰ 1-Click Native Recurring Bulk Delete Scheduler
- Queries existing recurring bulk delete operations in Dataverse (`asyncoperation` with `operationtype = 13`).
- **1-Click Native Provisions (Daily Recurrence)**:
  - `+ Completed System Jobs (>30 Days)`
  - `+ Failed Async Jobs (>60 Days)`
  - `+ Plugin Trace Logs (>14 Days)`
  - `+ Old Note Attachments (>365 Days)`
- Executes natively inside Dataverse via `BulkDeleteRequest` without requiring external schedulers or Power Automate flows.

### 5. 🔍 POA (PrincipalObjectAccess) Share Bloat Inspector
- Audits the `principalobjectaccess` table for capacity consumption and security bloat.
- Detects active shares held by **Disabled / Ex-Employee Users** (`systemuser.isdisabled = true`).
- **1-Click Share Cleanup**: Safely purge orphan shares granted to disabled users via `ExecuteMultipleRequest`.
- Table breakdown showing share distribution by entity type and risk assessment.

### 6. ☁️ Azure Blob Offloader & AzCopy Automation (99.8% Cost Cut)
- Offloading Dataverse files ($10/GB/month) to Azure Blob Storage Cool/Archive (~$0.001 - $0.01/GB/month) yields **up to 99.8% cost savings**.
- Built-in **1-Click PowerShell AzCopy Generator (`Export-DataverseToAzureBlob.ps1`)**:
  - Automatically configures AzCopy high-speed concurrent uploads to your Azure Storage Container.
  - Generates manifest index with checksum verification and fallback to Azure PowerShell `Az.Storage`.

### 7. 🧹 Plugin Trace Log (`plugintracelog`) Purger
- Direct analysis and 1-click batch purging of obsolete trace logs older than X days.
- Filter to keep exceptions/errors while clearing routine execution traces.

### 8. 🎯 Pareto 80/20 Cost Driver Hunter
- Automatically flags the exact 20% of tables driving 80% of your Microsoft storage invoice.
- Full search, filter, and sorting across record counts, total MB/GB, and percentage of overall spend.

### 9. 📜 Audit Partition Manager
- Visualizes start dates, end dates, and partition sizes using native Dataverse audit APIs.
- One-click deletion of the oldest audit partition via `DeleteAuditPartitionRequest`.

### 10. 📄 Executive HTML & CSV Reporting
- Professional HTML executive report ready to present directly to CIOs and Finance Directors.
- Full CSV export for Excel financial analysis and compliance records.

---

## 🛠️ Installation

### Option 1: XrmToolBox Tool Library (Recommended)
1. Launch **XrmToolBox**.
2. Go to **Tools** > **Tool Library**.
3. Search for `Dataverse Storage & Cost Reducer`.
4. Click **Install**.

### Option 2: Manual Installation
1. Download the latest `DataverseStorageCostReducer.dll` from the [Releases](https://github.com/apoorvgupta1709/DataverseStorageCostReducer/releases) page.
2. Copy the DLL into your XrmToolBox `Plugins` folder:
   - `%APPDATA%\MscrmTools\XrmToolBox\Plugins\`
3. Restart XrmToolBox.

---

## 🤝 Contributing & Sponsorship

If this tool helped your organization identify storage bloat and reduce thousands of dollars in cloud licensing fees, please consider supporting continued open-source development:

* **GitHub Sponsors**: [https://github.com/sponsors/apoorvgupta1709](https://github.com/sponsors/apoorvgupta1709)

---

## 📄 License
This project is licensed under the [MIT License](LICENSE).
Author: **Apoorv Gupta**
