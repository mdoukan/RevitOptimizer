using System;
using System.Threading.Tasks;

namespace RevitOptimizer.Core
{
    public class OptimizerEngine
    {
        public event Action<string>? OnLog;
        public event Action<SystemScanResult>? OnScanCompleted;
        public event Action? OnFinished;

        private SystemScanner _scanner;
        private SystemCleaner _cleaner;
        private ProcessManager _processManager;
        private Revit.RevitIniOptimizer _iniOptimizer;

        public OptimizerEngine()
        {
            _scanner = new SystemScanner();
            _cleaner = new SystemCleaner();
            _processManager = new ProcessManager();
            _iniOptimizer = new Revit.RevitIniOptimizer();

            _scanner.OnLog += Log;
            _cleaner.OnLog += Log;
            _processManager.OnLog += Log;
            _iniOptimizer.OnLog += Log;
        }

        private void Log(string message)
        {
            // Only prepend > if the message doesn't already have it
            if (!message.StartsWith(">"))
                OnLog?.Invoke($"> {message}");
            else
                OnLog?.Invoke(message);
        }

        public async Task RunOptimizationAsync()
        {
            Log("> Initializing Revit Performance Optimizer pipeline...");
            
            await Task.Run(() =>
            {
                var scanResult = _scanner.PerformScan();
                OnScanCompleted?.Invoke(scanResult);

                _cleaner.RunCleanup();
                _processManager.OptimizeEnvironment();
                _iniOptimizer.OptimizeIniFiles();
            });

            Log("> All optimizations applied successfully.");
            OnFinished?.Invoke();
        }
    }
}
