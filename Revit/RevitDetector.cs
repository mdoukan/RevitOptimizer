using System;
using System.IO;
using Microsoft.Win32;
using System.Collections.Generic;
using System.Linq;

namespace RevitOptimizer.Revit
{
    public class RevitDetector
    {
        public event Action<string>? OnLog;

        private void Log(string message)
        {
            OnLog?.Invoke($"> {message}");
        }

        public string? FindLatestRevitExecutable()
        {
            Log("Searching for Autodesk Revit installations...");

            var revitPaths = new List<string>();

            // 1. Check Program Files
            if (Directory.Exists(RevitPaths.ProgramFilesAutodesk))
            {
                string[] targetVersions = { "2022", "2023", "2024", "2025" };
                foreach (var version in targetVersions)
                {
                    string dir = Path.Combine(RevitPaths.ProgramFilesAutodesk, $"Revit {version}");
                    if (Directory.Exists(dir))
                    {
                        string exePath = Path.Combine(dir, "Revit.exe");
                        if (File.Exists(exePath))
                        {
                            revitPaths.Add(exePath);
                        }
                    }
                }
            }

            // 2. Check Registry as fallback
            try
            {
                #pragma warning disable CA1416 // Validate platform compatibility
                using (RegistryKey? key = Registry.LocalMachine.OpenSubKey(RevitPaths.RegistryAutodeskRevit))
                {
                    if (key != null)
                    {
                        foreach (string subKeyName in key.GetSubKeyNames())
                        {
                            using (RegistryKey? subKey = key.OpenSubKey(subKeyName))
                            {
                                string? installPath = subKey?.GetValue("InstallationLocation") as string;
                                if (!string.IsNullOrEmpty(installPath))
                                {
                                    string exePath = Path.Combine(installPath, "Revit.exe");
                                    if (File.Exists(exePath) && !revitPaths.Contains(exePath))
                                    {
                                        revitPaths.Add(exePath);
                                    }
                                }
                            }
                        }
                    }
                }
                #pragma warning restore CA1416
            }
            catch { /* Ignore registry read errors */ }

            if (revitPaths.Count > 0)
            {
                var latestRevit = revitPaths.OrderByDescending(p => p).First();
                Log($"Found Revit executable: {latestRevit}");
                return latestRevit;
            }

            Log("WARNING: Could not detect any Autodesk Revit installation.");
            return null;
        }
    }
}
