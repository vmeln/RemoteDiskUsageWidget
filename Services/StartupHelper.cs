using System;
using Microsoft.Win32;

namespace RemoteDiskWidget.Services
{
    public static class StartupHelper
    {
        private const string AppName = "RemoteDiskWidget";
        private const string RegistryPath = @"Software\Microsoft\Windows\CurrentVersion\Run";

        public static bool IsStartupEnabled()
        {
            try
            {
                using RegistryKey? key = Registry.CurrentUser.OpenSubKey(RegistryPath, false);
                if (key == null) return false;
                
                var value = key.GetValue(AppName) as string;
                var exePath = Environment.ProcessPath;
                return string.Equals(value, exePath, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        public static void SetStartup(bool enable)
        {
            try
            {
                using RegistryKey? key = Registry.CurrentUser.OpenSubKey(RegistryPath, true);
                if (key == null) return;
                
                if (enable)
                {
                    var exePath = Environment.ProcessPath;
                    if (!string.IsNullOrEmpty(exePath))
                    {
                        key.SetValue(AppName, exePath);
                    }
                }
                else
                {
                    key.DeleteValue(AppName, false);
                }
            }
            catch
            {
                // Silently ignore permissions/registry errors
            }
        }
    }
}