using System;
using System.IO;
using System.Text;

namespace DataverseStorageCostReducer.AppCode.Services
{
    public static class AzCopyScriptGenerator
    {
        public static string GeneratePowerShellScript(
            string storageAccount,
            string containerName,
            string sasToken,
            string localArchiveDirectory)
        {
            var sb = new StringBuilder();

            sb.AppendLine("# ==============================================================================");
            sb.AppendLine("# Dataverse Storage Cost Reducer - Azure Blob Storage Offloader Script");
            sb.AppendLine("# Target Cost: ~$0.001 - $0.01 / GB / month (vs Dataverse $10.00 / GB / month)");
            sb.AppendLine($"# Generated on: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC");
            sb.AppendLine("# ==============================================================================");
            sb.AppendLine();
            sb.AppendLine("$ErrorActionPreference = 'Stop'");
            sb.AppendLine();
            sb.AppendLine($"$LocalSourceDir  = '{localArchiveDirectory.Replace("'", "''")}'");
            sb.AppendLine($"$StorageAccount  = '{storageAccount.Trim()}'");
            sb.AppendLine($"$ContainerName   = '{containerName.Trim()}'");
            sb.AppendLine($"$SasToken        = '{sasToken.Trim().TrimStart('?')}'");
            sb.AppendLine();
            sb.AppendLine("Write-Host '------------------------------------------------------------' -ForegroundColor Cyan");
            sb.AppendLine("Write-Host ' [Dataverse Storage Cost Reducer] Azure Blob Offloader' -ForegroundColor Cyan");
            sb.AppendLine("Write-Host '------------------------------------------------------------' -ForegroundColor Cyan");
            sb.AppendLine();
            sb.AppendLine("if (!(Test-Path -Path $LocalSourceDir)) {");
            sb.AppendLine("    Write-Error \"Local source archive directory does not exist: $LocalSourceDir\"");
            sb.AppendLine("    exit 1");
            sb.AppendLine("}");
            sb.AppendLine();
            sb.AppendLine("$FileCount = (Get-ChildItem -Path $LocalSourceDir -Recurse -File).Count");
            sb.AppendLine("$TotalBytes = (Get-ChildItem -Path $LocalSourceDir -Recurse -File | Measure-Object -Property Length -Sum).Sum");
            sb.AppendLine("$TotalMB = [Math]::Round($TotalBytes / 1MB, 2)");
            sb.AppendLine("$TotalGB = [Math]::Round($TotalBytes / 1GB, 3)");
            sb.AppendLine();
            sb.AppendLine("Write-Host \"[+] Found $FileCount files ($TotalMB MB / $TotalGB GB) to offload to Azure Blob Storage.\" -ForegroundColor Green");
            sb.AppendLine();
            sb.AppendLine("# Check if AzCopy is available");
            sb.AppendLine("$AzCopyCmd = Get-Command azcopy -ErrorAction SilentlyContinue");
            sb.AppendLine("if ($AzCopyCmd) {");
            sb.AppendLine("    Write-Host \"[+] AzCopy CLI detected. Running high-speed concurrent upload...\" -ForegroundColor Green");
            sb.AppendLine("    $DestinationUrl = \"https://$StorageAccount.blob.core.windows.net/$ContainerName/?$SasToken\"");
            sb.AppendLine("    azcopy copy \"$LocalSourceDir/*\" $DestinationUrl --recursive=true --block-blob-tier=Cool");
            sb.AppendLine("} else {");
            sb.AppendLine("    Write-Host \"[!] AzCopy CLI not found in PATH. Using Azure PowerShell Az.Storage module...\" -ForegroundColor Yellow");
            sb.AppendLine("    $Ctx = New-AzStorageContext -StorageAccountName $StorageAccount -SasToken $SasToken");
            sb.AppendLine("    Get-ChildItem -Path $LocalSourceDir -Recurse -File | ForEach-Object {");
            sb.AppendLine("        $RelativePath = $_.FullName.Substring($LocalSourceDir.Length).TrimStart('\\', '/')");
            sb.AppendLine("        Write-Host \"  -> Uploading: $RelativePath ...\"");
            sb.AppendLine("        Set-AzStorageBlobContent -Context $Ctx -Container $ContainerName -File $_.FullName -Blob $RelativePath -StandardBlobTier Cool -Force");
            sb.AppendLine("    }");
            sb.AppendLine("}");
            sb.AppendLine();
            sb.AppendLine("Write-Host '------------------------------------------------------------' -ForegroundColor Cyan");
            sb.AppendLine("Write-Host \"[SUCCESS] All files offloaded to Azure Blob Container '$ContainerName'!\" -ForegroundColor Green");
            sb.AppendLine("$EstimatedMonthlySavings = [Math]::Round($TotalGB * 9.99, 2)");
            sb.AppendLine("Write-Host \"[ROI] Estimated Monthly Savings: `$$EstimatedMonthlySavings / month\" -ForegroundColor Cyan");
            sb.AppendLine("Write-Host '------------------------------------------------------------' -ForegroundColor Cyan");

            return sb.ToString();
        }
    }
}
