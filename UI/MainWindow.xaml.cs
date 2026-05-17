using System;
using System.ComponentModel;
using System.Windows;
using RevitOptimizer.UI.ViewModels;
using RevitOptimizer.Core;
using System.Windows.Forms; // Native NotifyIcon

namespace RevitOptimizer.UI
{
    public partial class MainWindow : Window
    {
        private NotifyIcon _notifyIcon;
        private WatchdogService _watchdogService;

        public MainWindow()
        {
            InitializeComponent();
            var viewModel = new MainViewModel();
            viewModel.OnLogAppended += () => 
            {
                if (LogScrollViewer != null)
                {
                    LogScrollViewer.ScrollToEnd();
                }
            };
            DataContext = viewModel;

            InitializeTrayIcon();
            _watchdogService = new WatchdogService(_notifyIcon);
            _watchdogService.Start();
        }

        private void InitializeTrayIcon()
        {
            _notifyIcon = new NotifyIcon
            {
                Icon = System.Drawing.SystemIcons.Application,
                Visible = true,
                Text = "Revit Performance Optimizer Watchdog"
            };

            _notifyIcon.DoubleClick += (s, e) =>
            {
                ShowMainWindow();
            };

            var contextMenu = new ContextMenuStrip();
            contextMenu.Items.Add("Open", null, (s, e) => ShowMainWindow());
            contextMenu.Items.Add("Exit", null, (s, e) => HardExit());
            _notifyIcon.ContextMenuStrip = contextMenu;
        }

        private void ShowMainWindow()
        {
            Show();
            WindowState = WindowState.Normal;
            Activate();
        }

        private void Window_StateChanged(object sender, EventArgs e)
        {
            if (WindowState == WindowState.Minimized)
            {
                Hide();
            }
        }

        private void Window_Closing(object sender, CancelEventArgs e)
        {
            e.Cancel = true;
            Hide();
            _notifyIcon.ShowBalloonTip(3000, "Still Running", "Revit Optimizer is monitoring RAM in the background.", ToolTipIcon.Info);
        }

        private void HideToTray_Click(object sender, RoutedEventArgs e)
        {
            Hide();
            _notifyIcon.ShowBalloonTip(3000, "Active", "Revit Watchdog is now guarding system memory.", ToolTipIcon.Info);
        }

        private void HardExit()
        {
            _watchdogService.Stop();
            _notifyIcon.Visible = false;
            _notifyIcon.Dispose();
            System.Windows.Application.Current.Shutdown();
        }
    }
}
