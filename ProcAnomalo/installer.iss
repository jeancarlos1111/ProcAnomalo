[Setup]
AppId={{D373B28A-89FF-4AC2-BD36-B7E58C36025A}
AppName=ProcAnomalo
AppVersion=1.0.0
AppPublisher=Jean Zamora
AppPublisherURL=https://github.com/jeancarlos1111/ProcAnomalo
AppSupportURL=https://github.com/jeancarlos1111/ProcAnomalo/issues
AppUpdatesURL=https://github.com/jeancarlos1111/ProcAnomalo/releases
AppComments=Monitor de procesos con Detección de Anomalías basado en ML.NET
DefaultDirName={autopf}\ProcAnomalo
DisableProgramGroupPage=yes
OutputDir=Installer
OutputBaseFilename=ProcAnomalo_Setup_v1.0.0
Compression=lzma2/ultra64
SolidCompression=yes
WizardStyle=modern
SetupIconFile=app_icon.ico
UninstallDisplayIcon={app}\app_icon.ico
WizardImageFile=WizardImage.bmp
WizardSmallImageFile=WizardSmallImage.bmp
LicenseFile=License.txt
InfoBeforeFile=ManualUsuario.txt

[Languages]
Name: "spanish"; MessagesFile: "compiler:Languages\Spanish.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked
Name: "startup"; Description: "Iniciar ProcAnomalo automáticamente con Windows"; GroupDescription: "Opciones adicionales:"

[Files]
Source: "publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "app_icon.ico"; DestDir: "{app}"; Flags: ignoreversion
Source: "ManualUsuario.txt"; DestDir: "{app}"; Flags: isreadme

[Icons]
Name: "{autoprograms}\ProcAnomalo"; Filename: "{app}\ProcAnomalo.exe"; IconFilename: "{app}\app_icon.ico"
Name: "{autodesktop}\ProcAnomalo"; Filename: "{app}\ProcAnomalo.exe"; IconFilename: "{app}\app_icon.ico"; Tasks: desktopicon

[Registry]
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: string; ValueName: "ProcAnomalo"; ValueData: """{app}\ProcAnomalo.exe"""; Tasks: startup

[Run]
Filename: "{app}\ProcAnomalo.exe"; Description: "{cm:LaunchProgram,ProcAnomalo}"; Flags: nowait postinstall skipifsilent

