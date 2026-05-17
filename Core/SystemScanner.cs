using System;
using System.Management;
using System.IO;

namespace RevitOptimizer.Core
{
    public class SystemScanResult
    {
        public int Score { get; set; } = 100;
        public bool IsHdd { get; set; } = false;
        public string DriveType { get; set; } = "Unknown";
        public long TotalRamMB { get; set; }
        public long FreeRamMB { get; set; }
        public double RamUsagePercent => TotalRamMB > 0 ? ((TotalRamMB - FreeRamMB) / (double)TotalRamMB) * 100 : 0;
        public long FreeSystemDriveSpaceMB { get; set; }
    }

    public class SystemScanner
    {
        public event Action<string>? OnLog;

        private void Log(string message) => OnLog?.Invoke($"> {message}");

        public SystemScanResult PerformScan()
        {
            Log("Scanning system health and resources...");
            var result = new SystemScanResult();

            CheckDriveType(result);
            CheckMemory(result);
            CheckSystemDriveSpace(result);

            CalculateScore(result);

            Log($"System Health Score: {result.Score}/100");
            Log($"RAM Usage: {result.RamUsagePercent:F1}%");
            Log($"Free System Drive Space: {result.FreeSystemDriveSpaceMB / 1024} GB");

            if (result.IsHdd) Log("WARNING: HDD detected. Revit performance may be significantly degraded.");
            if (result.RamUsagePercent > 80) Log("WARNING: High RAM usage detected.");
            if (result.FreeSystemDriveSpaceMB < 20480) Log("WARNING: Less than 20GB of free space on system drive.");

            return result;
        }

        private void CheckDriveType(SystemScanResult result)
        {
            try
            {
                #pragma warning disable CA1416
                using (ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT * FROM Win32_DiskDrive"))
                {
                    foreach (ManagementObject queryObj in searcher.Get())
                    {
                        string mediaType = queryObj["MediaType"]?.ToString() ?? "";
                        if (mediaType.Contains("Fixed") || mediaType.Contains("Hard Disk") || mediaType.Contains("HDD"))
                        {
                            result.IsHdd = true;
                            result.DriveType = "HDD";
                            return; 
                        }
                    }
                    result.DriveType = "SSD/Unknown";
                }
                #pragma warning restore CA1416
            }
            catch { }
        }

        private void CheckMemory(SystemScanResult result)
        {
            try
            {
                #pragma warning disable CA1416
                using (ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT TotalVisibleMemorySize, FreePhysicalMemory FROM Win32_OperatingSystem"))
                {
                    foreach (ManagementObject queryObj in searcher.Get())
                    {
                        result.TotalRamMB = Convert.ToInt64(queryObj["TotalVisibleMemorySize"]) / 1024;
                        result.FreeRamMB = Convert.ToInt64(queryObj["FreePhysicalMemory"]) / 1024;
                    }
                }
                #pragma warning restore CA1416
            }
            catch { }
        }

        private void CheckSystemDriveSpace(SystemScanResult result)
        {
            try
            {
                string systemDrive = Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.System)) ?? "C:\\";
                DriveInfo drive = new DriveInfo(systemDrive);
                if (drive.IsReady)
                {
                    result.FreeSystemDriveSpaceMB = drive.AvailableFreeSpace / 1024 / 1024;
                }
            }
            catch { }
        }

        private void CalculateScore(SystemScanResult result)
        {
            int score = 100;
            if (result.IsHdd) score -= 20;
            if (result.RamUsagePercent > 85) score -= 15;
            else if (result.RamUsagePercent > 70) score -= 5;
            if (result.FreeSystemDriveSpaceMB < 10240) score -= 15; 
            else if (result.FreeSystemDriveSpaceMB < 20480) score -= 5; 
            
            result.Score = Math.Max(0, score);
        }
    }
}
