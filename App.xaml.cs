using System;
using System.Windows;
using Hardcodet.Wpf.TaskbarNotification;
using RemoteDiskWidget.Services;
using RemoteDiskWidget.ViewModels;
using RemoteDiskWidget.Views;

namespace RemoteDiskWidget
{
    public partial class App : Application
    {
        private TaskbarIcon? _notifyIcon;
        private SettingsService? _settingsService;
        private SshService? _sshService;
        private MainViewModel? _mainViewModel;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            _settingsService = new SettingsService();
            _sshService = new SshService(_settingsService);
            _mainViewModel = new MainViewModel(_sshService, _settingsService);

            MainWindow = new MainWindow
            {
                DataContext = _mainViewModel
            };

            // Set up System Tray
            _notifyIcon = new TaskbarIcon
            {
                IconSource = new System.Windows.Media.Imaging.BitmapImage(new Uri("pack://application:,,,/icon.ico", UriKind.Absolute)),
                ToolTipText = "Remote Disk Widget",
                ContextMenu = (System.Windows.Controls.ContextMenu)FindResource("TrayMenu")
            };

            MainWindow.Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _notifyIcon?.Dispose();
            base.OnExit(e);
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            if (_mainViewModel != null)
                _ = _mainViewModel.FetchDataAsync();
        }

        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            if (_settingsService == null || _sshService == null) return;

            var settingsVm = new SettingsViewModel(_settingsService, _sshService);
            var settingsWindow = new SettingsWindow
            {
                DataContext = settingsVm,
                Owner = MainWindow
            };
            settingsWindow.ShowDialog();
        }

        private void TrayMenu_Opened(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.ContextMenu menu)
            {
                foreach (var item in menu.Items)
                {
                    if (item is System.Windows.Controls.MenuItem menuItem && menuItem.Header?.ToString() == "Run on Startup")
                    {
                        menuItem.IsChecked = StartupHelper.IsStartupEnabled();
                    }
                }
            }
        }

        private void Startup_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.MenuItem menuItem)
            {
                StartupHelper.SetStartup(menuItem.IsChecked);
            }
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}