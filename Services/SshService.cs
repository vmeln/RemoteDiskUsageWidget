using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Renci.SshNet;
using RemoteDiskWidget.Models;

namespace RemoteDiskWidget.Services
{
    public class SshService
    {
        private readonly SettingsService _settingsService;

        public SshService(SettingsService settingsService)
        {
            _settingsService = settingsService;
        }

        private ConnectionInfo? GetConnectionInfo()
        {
            var settings = _settingsService.CurrentSettings;
            if (string.IsNullOrWhiteSpace(settings.Host) || string.IsNullOrWhiteSpace(settings.Username))
                return null;

            AuthenticationMethod authMethod;
            
            string keyPath = string.IsNullOrWhiteSpace(settings.PrivateKeyPath) ? string.Empty : settings.PrivateKeyPath.Trim(' ', '"', '\'');

            if (!string.IsNullOrWhiteSpace(keyPath) && System.IO.File.Exists(keyPath))
            {
                string plainPassword = SecurityHelper.Decrypt(settings.EncryptedPassword);
                PrivateKeyFile privateKeyFile;
                if (!string.IsNullOrEmpty(plainPassword))
                {
                    privateKeyFile = new PrivateKeyFile(keyPath, plainPassword);
                }
                else
                {
                    privateKeyFile = new PrivateKeyFile(keyPath);
                }
                authMethod = new PrivateKeyAuthenticationMethod(settings.Username, privateKeyFile);
            }
            else
            {
                // Fallback to password authentication
                string plainPassword = SecurityHelper.Decrypt(settings.EncryptedPassword);
                authMethod = new PasswordAuthenticationMethod(settings.Username, plainPassword);
            }

            return new ConnectionInfo(settings.Host, settings.Port, settings.Username, authMethod);
        }

        public async Task<List<DiskInfo>> GetDiskInfoAsync()
        {
            return await Task.Run(() =>
            {
                var diskInfos = new List<DiskInfo>();

                try
                {
                    var connectionInfo = GetConnectionInfo();
                    if (connectionInfo == null)
                        return diskInfos;

                    using (var client = new SshClient(connectionInfo))
                    {
                        client.Connect();

                        // Command gets sizes in 1-byte blocks. Ignores virtual filesystems.
                        var cmd = client.CreateCommand("df -T -x tmpfs -x devtmpfs -x squashfs -x overlay -B1");
                        var result = cmd.Execute();

                        var lines = result.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
                        
                        // Skip header
                        foreach (var line in lines.Skip(1))
                        {
                            var parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                            if (parts.Length >= 7)
                            {
                                var info = new DiskInfo
                                {
                                    Filesystem = parts[0],
                                    TotalBytes = long.TryParse(parts[2], out var total) ? total : 0,
                                    UsedBytes = long.TryParse(parts[3], out var used) ? used : 0,
                                    FreeBytes = long.TryParse(parts[4], out var free) ? free : 0,
                                    MountPoint = parts[6]
                                };
                                diskInfos.Add(info);
                            }
                        }
                        
                        client.Disconnect();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"SSH Error: {ex.Message}");
                    // Could throw or handle specifically
                }

                return diskInfos;
            });
        }
        
        public async Task<(bool Success, string ErrorMessage)> TestConnectionAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    var connectionInfo = GetConnectionInfo();
                    if (connectionInfo == null) return (false, "Missing host or username.");

                    using (var client = new SshClient(connectionInfo))
                    {
                        client.Connect();
                        bool isConnected = client.IsConnected;
                        client.Disconnect();
                        return (isConnected, isConnected ? string.Empty : "Failed to connect.");
                    }
                }
                catch (Exception ex)
                {
                    return (false, ex.Message);
                }
            });
        }
    }
}