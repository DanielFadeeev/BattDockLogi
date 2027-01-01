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

Choose **Updates → Check for updates** to query the latest stable release of [DanielFadeeev/TaskbarLogiBattery](https://github.com/DanielFadeeev/TaskbarLogiBattery/releases). There are no startup or scheduled checks. Confirm to download, install and restart.

The app checks the size, GitHub SHA-256 digest, assembly name and version before replacing the executable. It keeps a `.bak` file alongside it. To roll back, quit and restore the backup under the original filename. Preferences remain in `HKCU\Software\TaskbarLogiBattery`.

When upgrading from 1.1.1, exit the app and replace the executable manually once.

## Build

Run `build.bat` on 64-bit Windows with the .NET Framework 4.x C# 5 compiler. No SDK or NuGet packages required.

Run `tests\run.bat` offline or `tests\run.bat --online` for a temporary download and replacement test.

## Attribution

Independent modification, unaffiliated with Logitech. This is not an official release by the original author. The original icons and copyright notice are retained. Open **About and license** to read the embedded MIT license.

Based on [TaskbarLogiBattery 1.1.0](https://github.com/batuhanbecel/TaskbarLogiBattery/tree/f3883064aa8e4254efc3c8605b20ee9e66420940) by Batuhan Becel. [MIT license](LICENSE).
