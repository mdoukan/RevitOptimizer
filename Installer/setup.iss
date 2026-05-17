[Setup]
; AppId is uniquely generated. This ensures future updates overwrite correctly.
AppId={{8A124456-7890-1234-5678-1234567890AB}
AppName=Revit Performance Optimizer
AppVersion=1.0.0
AppPublisher=BIM Performance Tools
AppPublisherURL=https://www.bimperformancetools.com/
AppSupportURL=https://www.bimperformancetools.com/support/
AppUpdatesURL=https://www.bimperformancetools.com/updates/
DefaultDirName={autopf}\RevitOptimizer
DefaultGroupName=Revit Performance Optimizer
AllowNoIcons=yes
; Explicitly enable uninstaller creation
Uninstallable=yes
UninstallDisplayName=Revit Performance Optimizer
UninstallDisplayIcon={app}\RevitOptimizer.exe
OutputDir=Output
OutputBaseFilename=RevitOptimizer_Setup_v1.0
Compression=lzma2/ultra64
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64
ArchitecturesInstallIn64BitMode=x64

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
; You will need to publish the app using: dotnet publish -c Release -r win-x64 --self-contained true
Source: "..\bin\Release\net8.0-windows\win-x64\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\Revit Performance Optimizer"; Filename: "{app}\RevitOptimizer.exe"
Name: "{group}\{cm:UninstallProgram,Revit Performance Optimizer}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\Revit Performance Optimizer"; Filename: "{app}\RevitOptimizer.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\RevitOptimizer.exe"; Description: "{cm:LaunchProgram,Revit Performance Optimizer}"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
; Ensures completely clean uninstallation by removing left-over data
Type: filesandordirs; Name: "{app}"
