#define Product "BattDockLogi"
#define FullVersion GetVersionNumbersString("..\BattDockLogi.exe")
#define Version RemoveFileExt(FullVersion)
[Setup]
AppId=DanielFadeeev.BattDockLogi
AppName={#Product}
AppVersion={#Version}
AppPublisher=DanielFadeeev
AppPublisherURL=https://github.com/DanielFadeeev/BattDockLogi
VersionInfoVersion={#FullVersion}
DefaultDirName={localappdata}\Programs\{#Product}
PrivilegesRequired=lowest
DisableProgramGroupPage=yes
LicenseFile=..\LICENSE
OutputDir=..\dist
OutputBaseFilename={#Product}-Setup-{#Version}
SetupIconFile=..\assets\app.ico
UninstallDisplayIcon={app}\{#Product}.exe
WizardStyle=modern
Compression=lzma2
SolidCompression=yes
CloseApplications=yes
RestartApplications=no

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"

[Files]
Source: "..\BattDockLogi.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\LICENSE"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{userprograms}\{#Product}"; Filename: "{app}\{#Product}.exe"

[Run]
Filename: "{app}\{#Product}.exe"; Description: "{cm:LaunchProgram,{#Product}}"; Flags: nowait postinstall skipifsilent

[Registry]
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueName: "{#Product}"; Flags: dontcreatekey uninsdeletevalue
