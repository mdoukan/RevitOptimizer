using System;
using RevitOptimizer.UI.ViewModels;

namespace RevitOptimizer.UI.ViewModels
{
    public class AddinViewModel : ObservableObject
    {
        private string _name = string.Empty;
        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        private string _filePath = string.Empty;
        public string FilePath
        {
            get => _filePath;
            set => SetProperty(ref _filePath, value);
        }

        private string _version = string.Empty;
        public string Version
        {
            get => _version;
            set => SetProperty(ref _version, value);
        }

        private bool _isEnabled;
        public bool IsEnabled
        {
            get => _isEnabled;
            set
            {
                if (SetProperty(ref _isEnabled, value))
                {
                    OnToggled?.Invoke(this, value);
                }
            }
        }

        public Action<AddinViewModel, bool>? OnToggled { get; set; }
    }
}
