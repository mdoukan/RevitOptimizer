using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Management;

namespace RevitOptimizer.Core
{
    public class WatchdogService
    {
        private bool _isRunning = false;
        private NotifyIcon? _notifyIcon;
        private ProcessManager _processManager;

        public WatchdogService(NotifyIcon notifyIcon)
        {
            _notifyIcon = notifyIcon;
            _processManager = new ProcessManager();
        }

        public void Start()
        {
            if (_isRunning) return;
            _isRunning = true;
            
            Task.Run(async () => await WatchLoopAsync());
        }

        public void Stop()
        {
            _isRunning = false;
        }

        private async Task WatchLoopAsync()
        {
            while (_isRunning)
            {
                try
                {
                    var revitProcesses = Process.GetProcessesByName("Revit");
                    if (revitProcesses.Length > 0)
                    {
                        double ramUsage = GetSystemRamUsage();
                        if (ramUsage > 90)
                        {
                            ShowWarning("CRITICAL RAM USAGE", "System RAM usage has exceeded 90%. Please Sync to Central and restart Revit to prevent crashes.");
                            
                            // Sleep longer after a warning to avoid spamming
                            await Task.Delay(TimeSpan.FromMinutes(10));
                            continue;
                        }
                        else if (ramUsage > 75)
                        {
                            // Trim background processes dynamically
                            _processManager.OptimizeEnvironment(); 
                        }
                    }
                }
                catch { }

                await Task.Delay(TimeSpan.FromSeconds(30));
            }
        }

        private double GetSystemRamUsage()
        {
            try
            {
                #pragma warning disable CA1416
                using (ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT TotalVisibleMemorySize, FreePhysicalMemory FROM Win32_OperatingSystem"))
                {
                    foreach (ManagementObject queryObj in searcher.Get())
                    {
                        long total = Convert.ToInt64(queryObj["TotalVisibleMemorySize"]);
                        long free = Convert.ToInt64(queryObj["FreePhysicalMemory"]);
                        return ((total - free) / (double)total) * 100;
                    }
                }
                #pragma warning restore CA1416
            }
            catch { }
            return 0;
        }

        private void ShowWarning(string title, string text)
        {
            if (_notifyIcon != null)
            {
                _notifyIcon.ShowBalloonTip(10000, title, text, ToolTipIcon.Warning);
            }
        }
    }
}
