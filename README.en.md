<div align="center">

<a href="README.md">Русский</a> · <b>English</b>

<img src="assets/app.png" width="88" alt="">

# TaskbarLogiBattery

Logitech battery levels on the Windows 11 taskbar without G HUB.

[Download EXE](https://github.com/DanielFadeeev/TaskbarLogiBattery/releases/latest/download/TaskbarLogiBattery.exe) · [Releases](https://github.com/DanielFadeeev/TaskbarLogiBattery/releases) · [Changelog](CHANGELOG.md)

</div>

## Installation

Save **TaskbarLogiBattery.exe** in a permanent folder and run it. Exit the original app first if it is running. Click the widget for device details, right-click for settings and drag to reposition it. Choose **Start with Windows** for automatic startup.

## Settings

Select **Language / Dil → English** to override the Windows language. To avoid duplicate indicators, turn off **Taskbar → Show the tray icon too**. For separate tray icons, enable the tray and choose **Tray icon → One icon per device**.

## Manual updates

The app has no automatic update checks, downloads or installations. Select **Updates → View releases on GitHub**. For notifications, use **Watch → Custom → Releases** on GitHub.

Download the new EXE, choose **Exit**, replace the old file and launch it again. Preferences and device aliases are stored under `HKCU\Software\TaskbarLogiBattery`.

## Build

Run `build.bat` on 64-bit Windows with the .NET Framework 4.x C# 5 compiler. No SDK or NuGet packages required.

Based on [TaskbarLogiBattery 1.1.0](https://github.com/batuhanbecel/TaskbarLogiBattery/tree/f3883064aa8e4254efc3c8605b20ee9e66420940) by Batuhan Becel. [MIT license](LICENSE).
