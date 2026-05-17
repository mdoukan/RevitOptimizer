using System;
using System.Collections.Generic;
using System.IO;
using RevitOptimizer.UI.ViewModels;

namespace RevitOptimizer.Revit
{
    public class AddinManager
    {
        public event Action<string>? OnLog;

        private void Log(string message) => OnLog?.Invoke($"> {message}");

        public List<AddinViewModel> LoadAddins()
        {
            Log("Scanning for Revit Add-ins...");
            var addins = new List<AddinViewModel>();

            string programData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

            string[] basePaths = {
                Path.Combine(programData, "Autodesk", "Revit", "Addins"),
                Path.Combine(appData, "Autodesk", "Revit", "Addins")
            };

            foreach (var basePath in basePaths)
            {
                if (!Directory.Exists(basePath)) continue;

                string[] targetVersions = { "2022", "2023", "2024", "2025" };
                foreach (var version in targetVersions)
                {
                    string versionPath = Path.Combine(basePath, version);
                    if (Directory.Exists(versionPath))
                    {
                        // Scan for enabled addins
                        var enabledFiles = Directory.GetFiles(versionPath, "*.addin", SearchOption.TopDirectoryOnly);
                        foreach (var file in enabledFiles)
                        {
                            addins.Add(CreateViewModel(file, version, true));
                        }

                        // Scan for disabled addins
                        var disabledFiles = Directory.GetFiles(versionPath, "*.addin.disabled", SearchOption.TopDirectoryOnly);
                        foreach (var file in disabledFiles)
                        {
                            addins.Add(CreateViewModel(file, version, false));
                        }
                    }
                }
            }

            Log($"Found {addins.Count} add-ins across all target Revit versions.");
            return addins;
        }

        private AddinViewModel CreateViewModel(string filePath, string version, bool isEnabled)
        {
            string name = Path.GetFileNameWithoutExtension(filePath);
            if (name.EndsWith(".addin")) // Case where it's .addin.disabled
                name = Path.GetFileNameWithoutExtension(name);

            var vm = new AddinViewModel
            {
                Name = name,
                FilePath = filePath,
                Version = version,
                IsEnabled = isEnabled
            };

            vm.OnToggled = HandleToggle;
            return vm;
        }

        private void HandleToggle(AddinViewModel vm, bool enable)
        {
            try
            {
                string dir = Path.GetDirectoryName(vm.FilePath)!;
                string newExt = enable ? ".addin" : ".addin.disabled";
                
                // Original file name without any extension
                string baseName = vm.Name;
                string newFilePath = Path.Combine(dir, baseName + newExt);

                if (File.Exists(vm.FilePath))
                {
                    File.Move(vm.FilePath, newFilePath);
                    vm.FilePath = newFilePath;
                    Log($"{(enable ? "Enabled" : "Disabled")} add-in: {vm.Name} (Revit {vm.Version})");
                }
            }
            catch (Exception ex)
            {
                Log($"ERROR: Failed to toggle add-in {vm.Name}. {ex.Message}");
                // Revert UI state if failed
                vm.OnToggled = null;
                vm.IsEnabled = !enable;
                vm.OnToggled = HandleToggle;
            }
        }
    }
}
