using System;
using System.Diagnostics;
using System.IO;

namespace RevitOptimizer.Revit
{
    public class RevitLauncher
    {
        public event Action<string>? OnLog;

        private void Log(string message)
        {
            OnLog?.Invoke($"> {message}");
        }

        public bool Launch(string exePath)
        {
            if (string.IsNullOrEmpty(exePath) || !File.Exists(exePath))
            {
                Log("Cannot launch Revit: Executable path is invalid.");
                return false;
            }

            try
            {
                Log($"Launching Revit: {exePath}");
                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = exePath,
                    UseShellExecute = true,
                    WorkingDirectory = Path.GetDirectoryName(exePath)
                };

                Process? revitProcess = Process.Start(startInfo);

                if (revitProcess != null)
                {
                    Log("Applying HIGH priority to Revit process...");
                    try
                    {
                        System.Threading.Thread.Sleep(2000); 
                        revitProcess.PriorityClass = ProcessPriorityClass.High;
                        Log("Revit process priority set to HIGH.");
                    }
                    catch
                    {
                        Log("WARNING: Could not set Revit to HIGH priority (needs Admin rights).");
                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                Log($"ERROR: Failed to launch Revit. {ex.Message}");
            }

            return false;
        }
    }
}
