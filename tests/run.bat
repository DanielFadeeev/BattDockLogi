@echo off
setlocal
cd /d "%~dp0.."
set "OUT=%TEMP%\BattDockLogi-tests-%RANDOM%-%RANDOM%"
mkdir "%OUT%" || exit /b 1
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /langversion:5 /codepage:65001 /r:System.Web.Extensions.dll /out:"%OUT%\UpdateTests.exe" src\ManualUpdate.cs src\Battery.cs tests\BatteryTests.cs tests\UpdateTests.cs || exit /b 1
"%OUT%\UpdateTests.exe" %*
set "RC=%errorlevel%"
if exist "%OUT%\UpdateTests.exe.download" del "%OUT%\UpdateTests.exe.download"
del "%OUT%\UpdateTests.exe"
rmdir "%OUT%"
exit /b %RC%
