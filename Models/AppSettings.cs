using System.Collections.Generic;

namespace RemoteDiskWidget.Models
{
    public class AppSettings
    {
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; } = 22;
        public string Username { get; set; } = string.Empty;
        public string EncryptedPassword { get; set; } = string.Empty;
        public string PrivateKeyPath { get; set; } = string.Empty;
        public int RefreshIntervalSeconds { get; set; } = 60;
        public List<string> SelectedDrives { get; set; } = new List<string> { "/" };
    }
}