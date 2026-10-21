; Inno Setup Script for LushCare v26.01 Pro (Facebook Automation)
#define MyAppName "LushCare"
#define MyAppVersion "26.01"
#define MyAppPublisher "LushCare Tech"
#define MyAppExeName "LushCare.exe"
#define SourceDir "bin\Release\net48"

[Setup]
AppId={{8B5A24D9-6A10-4F2A-97C5-6D48F0953E2A}}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName} {#MyAppVersion} Pro
AppPublisher={#MyAppPublisher}
DefaultDirName=C:\LushCare
DefaultGroupName={#MyAppName}
AllowNoIcons=yes
OutputDir=Distributable
OutputBaseFilename=LushCare_Setup_v26.01_Full_Trial1Thang
SetupIconFile={#SourceDir}\icons\icon.ico
Compression=lzma2/ultra64
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=lowest
DisableProgramGroupPage=yes

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "{#SourceDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs; Excludes: "*.pdb,startup_log.txt,*.lic"

[Icons]
Name: "{autoprograms}\{#MyAppName}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; IconFilename: "{app}\icons\icon.ico"
Name: "{autoprograms}\{#MyAppName}\LushCare Updater"; Filename: "{app}\UpdaterApp.exe"; IconFilename: "{app}\icons\icon.ico"
Name: "{autoprograms}\{#MyAppName}\Gỡ cài đặt {#MyAppName}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; IconFilename: "{app}\icons\icon.ico"; Tasks: desktopicon
Name: "{autodesktop}\LushCare Updater"; Filename: "{app}\UpdaterApp.exe"; IconFilename: "{app}\icons\icon.ico"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent
