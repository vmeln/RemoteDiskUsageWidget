using System;

namespace RemoteDiskWidget.Models
{
    public class DiskInfo
    {
        public string MountPoint { get; set; } = string.Empty;
        public string Filesystem { get; set; } = string.Empty;
        public long TotalBytes { get; set; }
        public long UsedBytes { get; set; }
        public long FreeBytes { get; set; }
        public double PercentageUsed => TotalBytes == 0 ? 0 : (double)UsedBytes / TotalBytes * 100.0;
        
        public string TotalFormatted => FormatBytes(TotalBytes);
        public string FreeFormatted => FormatBytes(FreeBytes);

        private string FormatBytes(long bytes)
        {
            string[] suffixes = { "B", "KB", "MB", "GB", "TB", "PB" };
            int counter = 0;
            decimal number = (decimal)bytes;
            while (Math.Round(number / 1024) >= 1 && counter < suffixes.Length - 1)
            {
                number /= 1024;
                counter++;
            }
            return $"{number:n1} {suffixes[counter]}";
        }
    }
}