using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RemoteDiskWidget.Models;
using RemoteDiskWidget.Services;

namespace RemoteDiskWidget.ViewModels
{
    public partial class SettingsViewModel : ObservableObject
    {
        private readonly SettingsService _settingsService;
        private readonly SshService _sshService;
        private bool _drivesLoaded = false;

        [ObservableProperty]
        private AppSettings _settings;

        [ObservableProperty]
        private ObservableCollection<SelectableDrive> _availableDrives;

        [ObservableProperty]
        private string _testResult = string.Empty;

        public SettingsViewModel(SettingsService settingsService, SshService sshService)
        {
            _settingsService = settingsService;
            _sshService = sshService;
            _settings = _settingsService.CurrentSettings;
            AvailableDrives = new ObservableCollection<SelectableDrive>();
        }

        public bool RunOnStartup
        {
            get => StartupHelper.IsStartupEnabled();
            set
            {
                StartupHelper.SetStartup(value);
                OnPropertyChanged(nameof(RunOnStartup));
            }
        }

        public string GetDecryptedPassword()
        {
            return SecurityHelper.Decrypt(Settings.EncryptedPassword);
        }

        public void SetPassword(string plainPassword)
        {
            Settings.EncryptedPassword = SecurityHelper.Encrypt(plainPassword);
        }

        [RelayCommand]
        public async Task TestConnectionAsync()
        {
            TestResult = "Testing...";
            
            // Temporary save to allow SSH service to pick up changes
            _settingsService.SaveSettings();

            var result = await _sshService.TestConnectionAsync();
            TestResult = result.Success ? "Success!" : $"Failed: {result.ErrorMessage}";

            if (result.Success)
            {
                await LoadDrivesAsync();
            }
        }

        [RelayCommand]
        public void Save()
        {
            // Update selected drives ONLY if we loaded them. 
            // Otherwise we would wipe out the user's previously saved drives.
            if (_drivesLoaded)
            {
                Settings.SelectedDrives = AvailableDrives.Where(d => d.IsSelected).Select(d => d.MountPoint).ToList();
            }

            _settingsService.SaveSettings();
            
            if (Application.Current.MainWindow?.DataContext is MainViewModel mainVm)
            {
                mainVm.UpdateTimerInterval();
                _ = mainVm.FetchDataAsync();
            }

            // Close window - logic is usually in code-behind but for simplicity handled there
        }

        private async Task LoadDrivesAsync()
        {
            var drives = await _sshService.GetDiskInfoAsync();
            AvailableDrives.Clear();
            foreach (var d in drives)
            {
                AvailableDrives.Add(new SelectableDrive
                {
                    MountPoint = d.MountPoint,
                    Filesystem = d.Filesystem,
                    IsSelected = Settings.SelectedDrives.Contains(d.MountPoint)
                });
            }
            _drivesLoaded = true;
        }
    }

    public class SelectableDrive : ObservableObject
    {
        public string MountPoint { get; set; } = string.Empty;
        public string Filesystem { get; set; } = string.Empty;
        
        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set => SetProperty(ref _isSelected, value);
        }
    }
}