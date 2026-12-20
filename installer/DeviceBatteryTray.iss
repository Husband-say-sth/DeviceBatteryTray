#define MyAppName "外设电量"
#define MyAppVersion "1.0.1"
#define MyAppPublisher "DeviceBatteryTray"
#define MyAppExeName "DeviceBatteryTray.exe"

[Setup]
AppId={{EA3E2CE8-1223-48EC-ACB8-768E7DD75E06}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName} {#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppComments=Windows 托盘中的笔记本与外设电量监控工具
AppCopyright=Copyright (c) 2026 Husband-say-sth · BatteryTray (MIT) · Voltide (MIT)
DefaultDirName={autopf}\DeviceBatteryTray
DefaultGroupName={#MyAppName}
DisableDirPage=no
DisableProgramGroupPage=yes
DisableFinishedPage=no
AllowNoIcons=yes
PrivilegesRequired=admin
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0
CloseApplications=no
RestartApplications=no
SetupLogging=yes
WizardStyle=modern
OutputDir=..\dist
OutputBaseFilename=DeviceBatteryTray_Setup_{#MyAppVersion}
SetupIconFile=..\src\app.ico
UninstallDisplayIcon={app}\{#MyAppExeName}
UninstallDisplayName={#MyAppName} {#MyAppVersion}
VersionInfoVersion=1.0.1.0
VersionInfoCompany={#MyAppPublisher}
VersionInfoDescription={#MyAppName} 安装程序
VersionInfoProductName={#MyAppName}
VersionInfoProductVersion={#MyAppVersion}
VersionInfoCopyright=Copyright (c) 2026 Husband-say-sth · BatteryTray (MIT) · Voltide (MIT)
Compression=lzma2/ultra64
SolidCompression=yes

[Languages]
Name: "chinesesimplified"; MessagesFile: "ChineseSimplified.isl"

[Messages]
FinishedLabel=安装完成。点击“完成”后将启动外设电量并打开使用说明。

[Tasks]
Name: "desktopicon"; Description: "创建桌面快捷方式"; GroupDescription: "附加任务："; Flags: unchecked
Name: "autostart"; Description: "开机自动启动外设电量"; GroupDescription: "附加任务："

[Files]
Source: "..\dist\DeviceBatteryTray\DeviceBatteryTray.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\dist\DeviceBatteryTray\BatteryTray.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\dist\DeviceBatteryTray\README.md"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\dist\DeviceBatteryTray\LICENSE"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\dist\DeviceBatteryTray\THIRD_PARTY_NOTICES.md"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\dist\DeviceBatteryTray\LICENSE-BatteryTray.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\dist\DeviceBatteryTray\LICENSE-Voltide.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\dist\DeviceBatteryTray\THIRD_PARTY_LICENSES-BatteryTray.md"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\dist\DeviceBatteryTray\THIRD_PARTY_NOTICES-BatteryTray.md"; DestDir: "{app}"; Flags: ignoreversion

[Dirs]
Name: "{app}\data"; Permissions: users-modify

[Icons]
Name: "{group}\外设电量"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\使用说明"; Filename: "{app}\{#MyAppExeName}"; Parameters: "--guide"
Name: "{group}\卸载外设电量"; Filename: "{uninstallexe}"
Name: "{userdesktop}\外设电量"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Registry]
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: string; ValueName: "DeviceBatteryTray"; ValueData: """{app}\{#MyAppExeName}"" --background"; Flags: uninsdeletevalue; Tasks: autostart

[Run]
Filename: "{app}\{#MyAppExeName}"; Parameters: "--guide"; Description: "启动外设电量并查看使用说明"; Flags: nowait postinstall skipifsilent runasoriginaluser

[UninstallRun]
Filename: "{sys}\taskkill.exe"; Parameters: "/IM {#MyAppExeName} /F /T"; Flags: runhidden; RunOnceId: "StopDeviceBatteryTrayUninstall"
Filename: "{sys}\taskkill.exe"; Parameters: "/IM BatteryTray.exe /F"; Flags: runhidden; RunOnceId: "StopBatteryTrayUninstall"

[UninstallDelete]
Type: filesandordirs; Name: "{app}\data"

[Code]
function IsDotNet48Installed(): Boolean;
var
  Release: DWORD;
begin
  Result := RegQueryDWordValue(HKLM64, 'SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full', 'Release', Release) and (Release >= 528040);
end;

function InitializeSetup(): Boolean;
begin
  Result := IsDotNet48Installed();
  if not Result then
    MsgBox('此程序需要 .NET Framework 4.8。请先安装 .NET Framework 4.8，然后重新运行安装程序。', mbCriticalError, MB_OK);
end;

procedure KillRunningApp();
var
  ResultCode: Integer;
begin
  Exec(ExpandConstant('{sys}\taskkill.exe'), '/IM DeviceBatteryTray.exe /F /T', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
  Exec(ExpandConstant('{sys}\taskkill.exe'), '/IM BatteryTray.exe /F', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
begin
  KillRunningApp;
  Result := '';
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep = ssPostInstall then
  begin
    if not WizardIsTaskSelected('autostart') then
      RegDeleteValue(HKCU, 'Software\Microsoft\Windows\CurrentVersion\Run', 'DeviceBatteryTray');
  end;
end;