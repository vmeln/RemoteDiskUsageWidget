# Remote Disk Space Widget

A lightweight, elegant Windows desktop widget written in C# and WPF that monitors free disk space on a remote Linux machine over SSH.

## Features

- **Always on Desktop:** Stays cleanly on your desktop background behind all other windows (z-index: -999).
- **SSH PubKey Support:** Securely connects to your Linux server using an SSH private key (`.pem`, `.ppk`, `id_rsa`).
- **Disk Enumeration:** Automatically fetches available filesystems from your remote machine so you can select which drives to display.
- **Dynamic Theming:** Seamlessly integrates with Windows Light and Dark themes.
- **System Tray Integration:** Runs quietly in your system tray to allow quick access to settings and manual refreshing.

## Prerequisites

- Windows 10 or later
- [.NET 8.0 Desktop Runtime](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)

## How to Run

1. Clone the repository and navigate to the folder.
2. Build and run using the .NET CLI:
   ```bash
   dotnet run
   ```
3. A blank widget will appear on your desktop with a "Disconnected" message.

## Configuration

1. Look in your Windows **System Tray** (bottom right corner) for the "Info" icon.
2. Right-click the icon and select **Settings**.
3. Fill in the **Connection** details:
   - Host (IP or Domain)
   - Port (default 22)
   - Username
   - Path to your SSH Private Key
4. Click **Test Connection & Load Drives**.
5. Switch to the **Drives** tab and check the drives you want to monitor.
6. Click **Save**.

The widget will automatically refresh based on your selected interval.

## Under the Hood

- Written in **C# / .NET 8.0**.
- UI designed using **WPF** (Windows Presentation Foundation) with MVVM pattern using `CommunityToolkit.Mvvm`.
- SSH connection handled completely natively using `SSH.NET`.
- The widget intercepts standard Windows Desktop Window Manager calls (`SetWindowPos`) to lock itself to the background of your desktop (simulating a native widget).
