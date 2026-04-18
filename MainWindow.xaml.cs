using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using Microsoft.Win32;
using RemoteDiskWidget.Services;
using RemoteDiskWidget.ViewModels;

namespace RemoteDiskWidget
{
    public partial class MainWindow : Window
    {
        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        private const int HWND_BOTTOM = 1;
        private const uint SWP_NOSIZE = 0x0001;
        private const uint SWP_NOMOVE = 0x0002;
        private const uint SWP_NOACTIVATE = 0x0010;
        private const int WM_WINDOWPOSCHANGING = 0x0046;

        private const int GWL_EXSTYLE = -20;
        private const int WS_EX_TOOLWINDOW = 0x00000080;

        [DllImport("user32.dll", EntryPoint = "GetWindowLong")]
        private static extern int GetWindowLong32(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", EntryPoint = "GetWindowLongPtr")]
        private static extern IntPtr GetWindowLongPtr64(IntPtr hWnd, int nIndex);

        public static IntPtr GetWindowLong(IntPtr hWnd, int nIndex)
        {
            if (IntPtr.Size == 8)
                return GetWindowLongPtr64(hWnd, nIndex);
            else
                return new IntPtr(GetWindowLong32(hWnd, nIndex));
        }

        [DllImport("user32.dll", EntryPoint = "SetWindowLong")]
        private static extern int SetWindowLong32(IntPtr hWnd, int nIndex, int dwNewLong);

        [DllImport("user32.dll", EntryPoint = "SetWindowLongPtr")]
        private static extern IntPtr SetWindowLongPtr64(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

        public static IntPtr SetWindowLong(IntPtr hWnd, int nIndex, IntPtr dwNewLong)
        {
            if (IntPtr.Size == 8)
                return SetWindowLongPtr64(hWnd, nIndex, dwNewLong);
            else
                return new IntPtr(SetWindowLong32(hWnd, nIndex, dwNewLong.ToInt32()));
        }

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetWindowPlacement(IntPtr hWnd, ref WINDOWPLACEMENT lpwndpl);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetWindowPlacement(IntPtr hWnd, [In] ref WINDOWPLACEMENT lpwndpl);

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int X;
            public int Y;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct WINDOWPLACEMENT
        {
            public int length;
            public int flags;
            public int showCmd;
            public POINT ptMinPosition;
            public POINT ptMaxPosition;
            public RECT rcNormalPosition;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct WINDOWPOS
        {
            public IntPtr hwnd;
            public IntPtr hwndInsertAfter;
            public int x;
            public int y;
            public int cx;
            public int cy;
            public uint flags;
        }

        private const string RegistryKeyPath = @"Software\RemoteDiskWidget";

        public MainWindow()
        {
            InitializeComponent();
            ApplyTheme();
            SystemEvents.UserPreferenceChanged += SystemEvents_UserPreferenceChanged;
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            var hwnd = new WindowInteropHelper(this).Handle;

            // Hide from Alt+Tab
            var exStyle = GetWindowLong(hwnd, GWL_EXSTYLE);
            SetWindowLong(hwnd, GWL_EXSTYLE, new IntPtr(exStyle.ToInt64() | WS_EX_TOOLWINDOW));

            // Load window placement natively
            LoadWindowPlacement(hwnd);

            var source = HwndSource.FromHwnd(hwnd);
            source?.AddHook(WndProc);
            SendToBottom();
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            base.OnClosing(e);
            var hwnd = new WindowInteropHelper(this).Handle;
            SaveWindowPlacement(hwnd);
        }

        private void LoadWindowPlacement(IntPtr hwnd)
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(RegistryKeyPath))
                {
                    if (key != null)
                    {
                        string placementString = key.GetValue("WindowPlacement") as string;
                        if (!string.IsNullOrEmpty(placementString))
                        {
                            var parts = placementString.Split(',');
                            if (parts.Length == 10)
                            {
                                WINDOWPLACEMENT placement = new WINDOWPLACEMENT();
                                placement.length = Marshal.SizeOf(typeof(WINDOWPLACEMENT));
                                placement.flags = int.Parse(parts[0]);
                                placement.showCmd = int.Parse(parts[1]);
                                placement.ptMinPosition.X = int.Parse(parts[2]);
                                placement.ptMinPosition.Y = int.Parse(parts[3]);
                                placement.ptMaxPosition.X = int.Parse(parts[4]);
                                placement.ptMaxPosition.Y = int.Parse(parts[5]);
                                placement.rcNormalPosition.Left = int.Parse(parts[6]);
                                placement.rcNormalPosition.Top = int.Parse(parts[7]);
                                placement.rcNormalPosition.Right = int.Parse(parts[8]);
                                placement.rcNormalPosition.Bottom = int.Parse(parts[9]);

                                placement.showCmd = (placement.showCmd == 2) ? 1 : placement.showCmd; // if minimized, restore to normal

                                SetWindowPlacement(hwnd, ref placement);
                            }
                        }
                    }
                }
            }
            catch { }
        }

        private void SaveWindowPlacement(IntPtr hwnd)
        {
            try
            {
                WINDOWPLACEMENT placement = new WINDOWPLACEMENT();
                placement.length = Marshal.SizeOf(typeof(WINDOWPLACEMENT));
                if (GetWindowPlacement(hwnd, ref placement))
                {
                    string placementString = $"{placement.flags},{placement.showCmd},{placement.ptMinPosition.X},{placement.ptMinPosition.Y},{placement.ptMaxPosition.X},{placement.ptMaxPosition.Y},{placement.rcNormalPosition.Left},{placement.rcNormalPosition.Top},{placement.rcNormalPosition.Right},{placement.rcNormalPosition.Bottom}";

                    using (var key = Registry.CurrentUser.CreateSubKey(RegistryKeyPath))
                    {
                        key.SetValue("WindowPlacement", placementString);
                    }
                }
            }
            catch { }
        }

        private void SendToBottom()
        {
            var hwnd = new WindowInteropHelper(this).Handle;
            SetWindowPos(hwnd, new IntPtr(HWND_BOTTOM), 0, 0, 0, 0, SWP_NOSIZE | SWP_NOMOVE | SWP_NOACTIVATE);
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == WM_WINDOWPOSCHANGING)
            {
                var wp = Marshal.PtrToStructure<WINDOWPOS>(lParam);
                wp.hwndInsertAfter = new IntPtr(HWND_BOTTOM);
                Marshal.StructureToPtr(wp, lParam, false);
            }
            return IntPtr.Zero;
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                this.DragMove();
                var hwnd = new WindowInteropHelper(this).Handle;
                SaveWindowPlacement(hwnd);
            }
        }

        private void SystemEvents_UserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
        {
            if (e.Category == UserPreferenceCategory.General)
            {
                ApplyTheme();
            }
        }

        private void ApplyTheme()
        {
            bool isDark = false;
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    if (key != null)
                    {
                        var val = key.GetValue("AppsUseLightTheme");
                        if (val != null)
                        {
                            isDark = (int)val == 0;
                        }
                    }
                }
            }
            catch { }

            if (isDark)
            {
                Resources["WidgetBackgroundBrush"] = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(0xEE, 0x1E, 0x1E, 0x1E));
                Resources["TextBrush"] = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.White);
                Resources["SubTextBrush"] = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.LightGray);
                Resources["GaugeBackgroundBrush"] = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x44, 0x44, 0x44));
                Resources["GaugeForegroundBrush"] = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x4C, 0xC2, 0xFF));
            }
            else
            {
                Resources["WidgetBackgroundBrush"] = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(0xEE, 0xFF, 0xFF, 0xFF));
                Resources["TextBrush"] = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x33, 0x33, 0x33));
                Resources["SubTextBrush"] = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x66, 0x66, 0x66));
                Resources["GaugeBackgroundBrush"] = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0xDD, 0xDD, 0xDD));
                Resources["GaugeForegroundBrush"] = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x00, 0x78, 0xD7));
            }
        }
    }
}
