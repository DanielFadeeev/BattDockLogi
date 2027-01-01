@echo off
rem Builds BattDockLogi.exe with the C# compiler that ships with Windows (.NET Framework 4.x).
setlocal
set "ROOT=%~dp0"
set "BLE="
set "META=%WINDIR%\System32\WinMetadata"
if exist "%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\System.Runtime.WindowsRuntime.dll" if exist "%META%\Windows.Devices.winmd" if exist "%META%\Windows.Foundation.winmd" if exist "%META%\Windows.Storage.winmd" set BLE=/define:WINDOWS_BLE /r:System.Runtime.dll /r:System.Runtime.WindowsRuntime.dll /r:"%META%\Windows.Devices.winmd" /r:"%META%\Windows.Foundation.winmd" /r:"%META%\Windows.Storage.winmd"

"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:anycpu /optimize+ /codepage:65001 %BLE% ^
  /resource:"%ROOT%LICENSE",LICENSE /win32manifest:"%ROOT%app.manifest" /win32icon:"%ROOT%assets\app.ico" /out:"%ROOT%BattDockLogi.exe" ^
  /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Web.Extensions.dll ^
  "%ROOT%src\*.cs"
exit /b %errorlevel%
