using System;
using System.Diagnostics;
using System.Management;
using System.Runtime.InteropServices;

namespace RevitOptimizer.Core
{
    public class ProcessManager
    {
        public event Action<string>? OnLog;

        [DllImport("psapi.dll")]
        static extern int EmptyWorkingSet(IntPtr hwProc);

        private void Log(string message)
        {
            OnLog?.Invoke(message);
        }

        public void OptimizeEnvironment()
        {
            Log("Starting environment optimization...");
            CheckSystemStatus();
            ReduceBackgroundProcessPriority();
            TrimWorkingSet();
            Log("Environment optimization completed.");
        }

        private void CheckSystemStatus()
        {
            Log("Checking system status...");
            try
            {
                using (ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT * FROM Win32_DiskDrive"))
                {
                    foreach (ManagementObject queryObj in searcher.Get())
                    {
                        string mediaType = queryObj["MediaType"]?.ToString() ?? "";
                        string model = queryObj["Model"]?.ToString() ?? "";
                        if (mediaType.Contains("Fixed") || mediaType.Contains("Hard Disk"))
                        {
                            // A basic heuristic to detect HDD vs SSD if MediaType doesn't explicitly say SSD.
                            // In modern WMI, MSFT_PhysicalDisk is better, but this is a safe fallback.
                            Log($"Detected Drive: {model}");
                        }
                    }
                }
            }
            catch { Log("Could not query disk information."); }
        }

        private void ReduceBackgroundProcessPriority()
        {
            Log("Reducing priority of background apps...");
            string[] targetApps = { "chrome", "msedge", "Teams", "Discord", "slack", "Spotify" };

            foreach (string appName in targetApps)
            {
                Process[] processes = Process.GetProcessesByName(appName);
                foreach (Process proc in processes)
                {
                    try
                    {
                        if (proc.PriorityClass != ProcessPriorityClass.Idle)
                        {
                            proc.PriorityClass = ProcessPriorityClass.Idle;
                        }
                    }
                    catch { /* Ignore processes we can't access */ }
                }
            }
        }

        private void TrimWorkingSet()
        {
            Log("Trimming working set for system memory optimization...");
            try
            {
                Process[] processes = Process.GetProcesses();
                foreach (Process proc in processes)
                {
                    try
                    {
                        // Safely try to clear working set of allowed processes
                        // We skip critical system processes to avoid instability
                        if (proc.ProcessName != "svchost" && proc.ProcessName != "csrss" && proc.ProcessName != "smss")
                        {
                            EmptyWorkingSet(proc.Handle);
                        }
                    }
                    catch { /* Ignore processes we can't access */ }
                }
            }
            catch { Log("Failed to trim working set."); }
        }
    }
}
