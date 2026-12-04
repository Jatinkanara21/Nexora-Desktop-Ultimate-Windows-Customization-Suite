; NEXORA OS per-user x64 installer. Requires Inno Setup 6.
#define AppName "NEXORA OS"
#define AppVersion "1.0.0"
#define AppPublisher "NEXORA OS"
#define AppExeName "NexoraOS.exe"

[Setup]
AppId={{A9B08D66-5C75-4C4B-9B7D-6D31C0D4C52E}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher={#AppPublisher}
DefaultDirName={localappdata}\Programs\NexoraOS
DefaultGroupName=NEXORA OS
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64
ArchitecturesInstallIn64BitMode=x64
OutputDir=..\artifacts\installer
OutputBaseFilename=NexoraOS-Setup-x64
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
LicenseFile=..\LICENSE
UninstallDisplayIcon={app}\{#AppExeName}
CloseApplications=yes
RestartApplications=no
SetupLogging=yes

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional shortcuts:"; Flags: checkedonce
Name: "startup"; Description: "Launch NEXORA OS automatically when I sign in"; GroupDescription: "Startup options:"; Flags: unchecked
Name: "launchafterinstall"; Description: "Launch NEXORA OS after installation"; GroupDescription: "Finish:"; Flags: checkedonce

[Files]
Source: "..\artifacts\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\NEXORA OS"; Filename: "{app}\{#AppExeName}"; WorkingDir: "{app}"
Name: "{autodesktop}\NEXORA OS"; Filename: "{app}\{#AppExeName}"; WorkingDir: "{app}"; Tasks: desktopicon

[Registry]
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: string; ValueName: "NexoraOS"; ValueData: """{app}\{#AppExeName}"""; Tasks: startup; Flags: uninsdeletevalue

[Run]
Filename: "{app}\{#AppExeName}"; Description: "Launch NEXORA OS"; Flags: nowait postinstall skipifsilent; Tasks: launchafterinstall

; User configuration and original-settings snapshots in %AppData%\NexoraOS
; are intentionally preserved by uninstall and installer upgrades.
