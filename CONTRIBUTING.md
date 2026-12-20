# 贡献指南

感谢愿意改进 DeviceBatteryTray（外设电量）。

## 开发环境

- Windows 10/11 x64
- .NET Framework 4.8（系统自带 `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe`）
- 可选：Inno Setup 6（构建安装包）
- PowerShell 5.1 或 7+

## 本地构建

```powershell
.\build.ps1
```

编译产物输出到 `dist\DeviceBatteryTray\`。安装包与发布包：

```powershell
.\installer\build-installer.ps1
.\scripts\test.ps1
.\scripts\package-release.ps1
```

## 代码结构

- `src\Program.cs`：进程角色（guard / worker / collector）、托盘逻辑、设置与对话框
- `src\Ui.cs`：主面板与控件绘制
- `src\ModernMenu.cs`：自绘托盘/设备/悬浮条菜单
- `src\Backend.cs`：BatteryTray 后端调用与系统电池信息
- `src\Collector.cs`：独立采集进程、快照通信与全屏/GPU 降频
- `src\NameResolver.cs`：设备中文名称识别与在线翻译
- `src\History.cs`：电量历史与续航估算
- `src\CrashDiagnostics.cs`：崩溃报告
- `src\HidNative.cs`：HID 原生接口

## 提交问题与 PR

- 提交 Issue 时请附上程序版本、Windows 版本、外设品牌型号与连接方式，以及 `data\app.log` 或 `data\crashes\` 中的相关日志。
- 提交代码前请先执行 `.\build.ps1` 确认可通过编译，并尽量用离屏渲染或临时目录测试，避免影响正在运行的本机实例。
- 本程序坚持不接入任何提示音；修改对话框/菜单交互时请保持静默取消。
- 新增或更新用户可见功能时，请同步更新 `README.md`、`README.en.md` 与 `CHANGELOG.md`。
- 提交 PR 即表示你同意以 MIT 许可证贡献相关代码。