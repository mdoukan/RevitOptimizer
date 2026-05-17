using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using RevitOptimizer.Core;
using RevitOptimizer.Revit;

namespace RevitOptimizer.UI.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        private OptimizerEngine _engine;
        private RevitDetector _detector;
        private RevitLauncher _launcher;
        private AddinManager _addinManager;

        public ObservableCollection<AddinViewModel> Addins { get; } = new ObservableCollection<AddinViewModel>();

        private string _logs = string.Empty;
        public string Logs
        {
            get => _logs;
            set => SetProperty(ref _logs, value);
        }

        private string _systemScoreText = "System Score: --/100";
        public string SystemScoreText
        {
            get => _systemScoreText;
            set => SetProperty(ref _systemScoreText, value);
        }

        private Visibility _successOverlayVisibility = Visibility.Collapsed;
        public Visibility SuccessOverlayVisibility
        {
            get => _successOverlayVisibility;
            set => SetProperty(ref _successOverlayVisibility, value);
        }

        private string _revitStatusText = string.Empty;
        public string RevitStatusText
        {
            get => _revitStatusText;
            set => SetProperty(ref _revitStatusText, value);
        }

        private bool _isOptimizing = false;
        public bool IsOptimizing
        {
            get => _isOptimizing;
            set
            {
                if (SetProperty(ref _isOptimizing, value))
                {
                    OnPropertyChanged(nameof(CanOptimize));
                }
            }
        }

        public bool CanOptimize => !IsOptimizing;

        public RelayCommand OptimizeCommand { get; }
        public RelayCommand CloseCommand { get; }

        public event Action? OnLogAppended;

        public MainViewModel()
        {
            _engine = new OptimizerEngine();
            _detector = new RevitDetector();
            _launcher = new RevitLauncher();
            _addinManager = new AddinManager();

            _engine.OnLog += AppendLog;
            _engine.OnScanCompleted += (scanResult) => 
            {
                SystemScoreText = $"System Score: {scanResult.Score}/100";
            };
            _detector.OnLog += AppendLog;
            _launcher.OnLog += AppendLog;
            _addinManager.OnLog += AppendLog;
            
            _engine.OnFinished += OnOptimizationFinished;

            OptimizeCommand = new RelayCommand(async _ => await ExecuteOptimizeAsync(), _ => CanOptimize);
            CloseCommand = new RelayCommand(_ => System.Windows.Application.Current.Shutdown());

            LoadAddins();
        }

        private void LoadAddins()
        {
            var addinsList = _addinManager.LoadAddins();
            Addins.Clear();
            foreach (var addin in addinsList)
            {
                Addins.Add(addin);
            }
        }

        private void AppendLog(string message)
        {
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                Logs += message + Environment.NewLine;
                OnLogAppended?.Invoke();
            });
        }

        private async Task ExecuteOptimizeAsync()
        {
            IsOptimizing = true;
            Logs = string.Empty;
            SystemScoreText = "System Score: --/100";
            
            await _engine.RunOptimizationAsync();
        }

        private void OnOptimizationFinished()
        {
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                string? revitPath = _detector.FindLatestRevitExecutable();
                if (revitPath != null)
                {
                    bool launched = _launcher.Launch(revitPath);
                    RevitStatusText = launched ? "Revit is launching automatically..." : "Failed to launch Revit. You may start it manually.";
                }
                else
                {
                    RevitStatusText = "Revit installation not found. Please start it manually.";
                }

                SuccessOverlayVisibility = Visibility.Visible;
                IsOptimizing = false;
            });
        }
    }
}
