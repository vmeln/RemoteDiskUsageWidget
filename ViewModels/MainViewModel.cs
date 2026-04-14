using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RemoteDiskWidget.Models;
using RemoteDiskWidget.Services;

namespace RemoteDiskWidget.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly SshService _sshService;
        private readonly SettingsService _settingsService;
        private DispatcherTimer _timer = null!;

        [ObservableProperty]
        private ObservableCollection<DiskInfo> _drives;

        [ObservableProperty]
        private string _statusMessage = string.Empty;

        [ObservableProperty]
        private bool _isError;

        public MainViewModel(SshService sshService, SettingsService settingsService)
        {
            _sshService = sshService;
            _settingsService = settingsService;
            Drives = new ObservableCollection<DiskInfo>();
            
            SetupTimer();
            _ = FetchDataAsync();
        }

        private void SetupTimer()
        {
            _timer = new DispatcherTimer();
            _timer.Tick += async (s, e) => await FetchDataAsync();
            UpdateTimerInterval();
        }

        public void UpdateTimerInterval()
        {
            int interval = _settingsService.CurrentSettings.RefreshIntervalSeconds;
            if (interval < 10) interval = 10;
            _timer.Interval = TimeSpan.FromSeconds(interval);
            _timer.Start();
        }

        [RelayCommand]
        public async Task FetchDataAsync()
        {
            try
            {
                StatusMessage = "Updating...";
                IsError = false;

                var allDrives = await _sshService.GetDiskInfoAsync();
                
                if (allDrives.Count == 0)
                {
                    StatusMessage = "Disconnected";
                    IsError = true;
                    return;
                }

                var selectedMounts = _settingsService.CurrentSettings.SelectedDrives;
                var filtered = allDrives.Where(d => selectedMounts.Contains(d.MountPoint)).ToList();

                if (filtered.Count == 0)
                {
                    StatusMessage = $"No selected drives found (Total: {allDrives.Count})";
                    IsError = true;
                }
                else
                {
                    Drives.Clear();
                    foreach (var d in filtered)
                    {
                        Drives.Add(d);
                    }
                    StatusMessage = $"Updated: {DateTime.Now:HH:mm}";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error: {ex.Message}";
                IsError = true;
            }
        }
    }
}