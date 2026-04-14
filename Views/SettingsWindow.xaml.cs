using System.Windows;
using Microsoft.Win32;
using RemoteDiskWidget.ViewModels;

namespace RemoteDiskWidget.Views
{
    public partial class SettingsWindow : Window
    {
        public SettingsWindow()
        {
            InitializeComponent();
            this.Loaded += SettingsWindow_Loaded;
        }

        private void SettingsWindow_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is SettingsViewModel vm)
            {
                SshPasswordBox.Password = vm.GetDecryptedPassword();
            }
        }

        private void BrowseKey_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Key Files (*.pem;*.ppk;id_rsa)|*.pem;*.ppk;id_rsa|All files (*.*)|*.*";
            if (openFileDialog.ShowDialog() == true)
            {
                if (DataContext is SettingsViewModel vm)
                {
                    vm.Settings.PrivateKeyPath = openFileDialog.FileName;
                }
            }
        }

        private void TestConnection_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is SettingsViewModel vm)
            {
                vm.SetPassword(SshPasswordBox.Password);
                vm.TestConnectionCommand.Execute(null);
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is SettingsViewModel vm)
            {
                vm.SetPassword(SshPasswordBox.Password);
            }
            this.DialogResult = true;
            this.Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}