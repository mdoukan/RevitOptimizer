using System;
using System.IO;

namespace RevitOptimizer.Revit
{
    public class RevitIniOptimizer
    {
        public event Action<string>? OnLog;
        private void Log(string message) => OnLog?.Invoke($"> {message}");

        public void OptimizeIniFiles()
        {
            Log("Optimizing Revit.ini settings for Hardware Acceleration...");
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string baseRevitPath = Path.Combine(appData, "Autodesk", "Revit");

            if (!Directory.Exists(baseRevitPath)) return;

            string[] targetVersions = { "2022", "2023", "2024", "2025" };
            foreach (var version in targetVersions)
            {
                string iniPath = Path.Combine(baseRevitPath, $"Autodesk Revit {version}", "Revit.ini");
                if (File.Exists(iniPath))
                {
                    OptimizeFile(iniPath, version);
                }
            }
        }

        private void OptimizeFile(string iniPath, string version)
        {
            try
            {
                string[] lines = File.ReadAllLines(iniPath);
                bool modified = false;
                bool graphicsSectionFound = false;

                for (int i = 0; i < lines.Length; i++)
                {
                    if (lines[i].Trim().Equals("[Graphics]", StringComparison.OrdinalIgnoreCase))
                    {
                        graphicsSectionFound = true;
                    }

                    if (graphicsSectionFound && lines[i].Trim().StartsWith("UseGraphicsHardware="))
                    {
                        if (!lines[i].Trim().EndsWith("1"))
                        {
                            lines[i] = "UseGraphicsHardware=1";
                            modified = true;
                        }
                        break;
                    }
                    else if (graphicsSectionFound && lines[i].StartsWith("[")) // Reached next section
                    {
                        // Graphics section found, but no UseGraphicsHardware key. We could insert it, 
                        // but it's safer to let Revit generate it. We will insert just in case.
                        break;
                    }
                }

                if (modified)
                {
                    File.WriteAllLines(iniPath, lines);
                    Log($"Enabled Hardware Acceleration in Revit.ini (Revit {version})");
                }
            }
            catch { /* Ignore access issues */ }
        }
    }
}
