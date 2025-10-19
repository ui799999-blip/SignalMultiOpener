[Setup]
AppName=SignalMultiOpener
AppVersion=1.0
DefaultDirName={pf}\SignalMultiOpener
DefaultGroupName=Signal多开管理器
OutputBaseFilename=SignalMultiOpener_Setup
Compression=lzma
SolidCompression=yes

[Files]
Source: "SignalMultiOpener.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "Resources\logo.png"; DestDir: "{app}\Resources"; Flags: ignoreversion
Source: "config.json"; DestDir: "{app}"; Flags: ignoreversion; Excludes: "*.user"
Source: "ReadMe.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "SignalData\*"; DestDir: "{app}\SignalData"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\Signal多开管理器"; Filename: "{app}\SignalMultiOpener.exe"
Name: "{group}\卸载 Signal多开管理器"; Filename: "{uninstallexe}"
Name: "{userdesktop}\Signal多开管理器"; Filename: "{app}\SignalMultiOpener.exe"; Tasks: desktopicon

[Tasks]
Name: "desktopicon"; Description: "在桌面创建快捷方式"; GroupDescription: "附加任务："

[Run]
Filename: "{app}\SignalMultiOpener.exe"; Description: "运行 Signal多开管理器"; Flags: nowait postinstall skipifsilent