[Setup]
AppName=hyxutil
AppVerName=hyxutil
AppVersion=2.3.0
AppPublisher=hyxfv
AppPublisherURL=https://github.com/hyxfv
DefaultDirName={autopf}\hyxutil
DefaultGroupName=hyxutil
OutputDir=dist
OutputBaseFilename=hyxutil-Setup
Compression=lzma
SolidCompression=yes
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=admin
WizardStyle=modern
SetupIconFile=..\src\hyxutil.App\app.ico

[Files]
Source: "publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\hyxutil"; Filename: "{app}\hyxutil.exe"
Name: "{autodesktop}\hyxutil"; Filename: "{app}\hyxutil.exe"; Tasks: desktopicon

[Tasks]
Name: "desktopicon"; Description: "Create a &desktop shortcut"; GroupDescription: "Additional icons:"; Flags: unchecked

[Run]
Filename: "{app}\hyxutil.exe"; Description: "Launch hyxutil"; Flags: nowait postinstall skipifsilent
