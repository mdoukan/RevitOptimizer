using System;
using System.IO;

namespace RevitOptimizer.Core
{
    public class SystemCleaner
    {
        public event Action<string>? OnLog;

        private void Log(string message)
        {
            OnLog?.Invoke(message);
        }

        public void RunCleanup()
        {
            Log("Starting system cleanup...");
            CleanTempFolder();
            CleanAutodeskCaches();
            Log("System cleanup completed.");
        }

        private void CleanTempFolder()
        {
            string tempPath = Path.GetTempPath();
            Log($"Cleaning Windows Temp Folder...");
            CleanDirectory(tempPath, "*.*", deleteSubDirs: true);
        }

        private void CleanAutodeskCaches()
        {
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

            // %LOCALAPPDATA%\Autodesk\Revit\
            string localRevitPath = Path.Combine(localAppData, "Autodesk", "Revit");
            if (Directory.Exists(localRevitPath))
            {
                Log("Cleaning Revit LocalAppData cache artifacts...");
                CleanRevitArtifacts(localRevitPath);
                
                // Collaboration Cache
                try 
                {
                    foreach (var dir in Directory.GetDirectories(localRevitPath, "Autodesk Revit *"))
                    {
                        string collabCache = Path.Combine(dir, "CollaborationCache");
                        if (Directory.Exists(collabCache))
                        {
                            Log($"Cleaning Collaboration Cache in {Path.GetFileName(dir)}...");
                            CleanDirectory(collabCache, "*.*", true);
                        }
                        
                        string pacCache = Path.Combine(dir, "PacCache");
                        if (Directory.Exists(pacCache))
                        {
                            Log($"Cleaning PacCache in {Path.GetFileName(dir)}...");
                            CleanDirectory(pacCache, "*.*", true);
                        }
                    }
                }
                catch { }
            }

            // %LOCALAPPDATA%\Autodesk\Web Services\
            string webServicesPath = Path.Combine(localAppData, "Autodesk", "Web Services");
            if (Directory.Exists(webServicesPath))
            {
                Log("Cleaning Autodesk Web Services cache...");
                CleanDirectory(webServicesPath, "*.log", true);
                CleanDirectory(webServicesPath, "*.tmp", true);
                CleanDirectory(webServicesPath, "*.cache", true);
            }

            // %APPDATA%\Autodesk\
            string appDataAutodesk = Path.Combine(appData, "Autodesk");
            if (Directory.Exists(appDataAutodesk))
            {
                Log("Cleaning Autodesk AppData temp artifacts...");
                CleanDirectory(appDataAutodesk, "*.tmp", true);
                CleanDirectory(appDataAutodesk, "*.dmp", true);
                CleanDirectory(appDataAutodesk, "*.bak", true);
            }

            // %LOCALAPPDATA%\Autodesk\Desktop Connector\
            string desktopConnectorPath = Path.Combine(localAppData, "Autodesk", "Desktop Connector");
            if (Directory.Exists(desktopConnectorPath))
            {
                Log("Cleaning Autodesk Desktop Connector logs and cache...");
                CleanDirectory(desktopConnectorPath, "*.log", true);
                CleanDirectory(desktopConnectorPath, "*.tmp", true);
                CleanDirectory(desktopConnectorPath, "*.dmp", true);
            }
            string appDataAddins = Path.Combine(appData, "Autodesk", "Revit", "Addins");
            if (Directory.Exists(appDataAddins))
            {
                Log("Cleaning Add-ins cache...");
                CleanDirectory(appDataAddins, "*.tmp", true);
                CleanDirectory(appDataAddins, "*.log", true);
                CleanDirectory(appDataAddins, "*.cache", true);
            }
        }

        private void CleanRevitArtifacts(string basePath)
        {
            CleanDirectory(basePath, "*.tmp", true);
            CleanDirectory(basePath, "*.dmp", true);
            CleanDirectory(basePath, "*.journal", true);
            CleanDirectory(basePath, "*.000*.rvt", true);
            CleanDirectory(basePath, "*.000*.rfa", true);
        }

        private void CleanDirectory(string path, string searchPattern, bool deleteSubDirs)
        {
            if (!Directory.Exists(path)) return;

            try
            {
                var files = Directory.GetFiles(path, searchPattern, deleteSubDirs ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly);
                foreach (var file in files)
                {
                    try
                    {
                        File.Delete(file);
                    }
                    catch { /* Ignore locked files */ }
                }
            }
            catch { /* Ignore unauthorized access */ }
        }
    }
}
