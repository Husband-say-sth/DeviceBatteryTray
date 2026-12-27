# 外设电量 · DeviceBatteryTray

[English](README.en.md) | **中文**

Windows 任务栏托盘中的笔记本与外设电量监控工具。鼠标、键盘、手柄、耳机、手机等无线设备的电量，以及笔记本电池状态，打开面板就能看到。

![Windows 10/11 x64](https://img.shields.io/badge/Windows-10%20%7C%2011%20x64-0078D6?logo=windows)
![Version 1.0.11](https://img.shields.io/badge/version-1.0.11-blue)
![License MIT](https://img.shields.io/badge/license-MIT-green)
![.NET Framework 4.8](https://img.shields.io/badge/.NET%20Framework-4.8-512BD4)

![主面板浅色模式](docs/images/main-light.png)

## 直接下载

前往 [Releases](../../releases/latest) 下载最新版本：

- **安装版（推荐）**：`DeviceBatteryTray_Setup_1.0.11.exe`，可选安装目录、桌面快捷方式和开机自启，自带给卸载项
- **便携版**：`DeviceBatteryTray-1.0.11-win-x64.zip`，解压后直接运行 `DeviceBatteryTray.exe`
- **校验和**：`SHA256SUMS.txt`，可用 `certutil -hashfile 文件名 SHA256` 核对

> 当前安装包未做商业代码签名，Windows SmartScreen 可能提示“未知发布者”。确认文件来自本仓库 Release 后，点击“更多信息 → 仍要运行”即可。

## 功能亮点

- **笔记本 + 外设一起看**：顶部固定显示笔记本电池型号、电量与充电状态；下方按“已连接 / 未连接 / 已隐藏”分类展示所有记录过的外设。
- **多种连接方式**：自动区分蓝牙、2.4G 接收器与有线，显示电量、充电状态或“电量不可用”。
- **前后台独立刷新**：面板打开时使用前台间隔，收起到托盘后使用后台间隔（默认 60 秒 / 600 秒），支持 1–86400 秒。
- **低电量与状态提醒**：全局默认阈值 + 单设备阈值，支持充满提醒、断连提醒与勿扰时段；所有提醒弹窗均为程序自绘，不依赖系统通知，且全程不播放提示音。
- **电量历史与续航估算**：按设备记录最近 7 天采样，查看 24 小时 / 7 天曲线与剩余续航估算。
- **桌面悬浮电量条**：可拖动、可调透明度、支持迷你模式与自定义显示设备；双击可切换主面板。
- **托盘快捷设备菜单**：右键托盘图标直接展开“已连接设备电量”子菜单，低电量设备高亮，点击设备即可打开面板并定位到对应行。
- **个性化与配置备份**：设备中文名称自动识别、中英文显示切换、重命名、置顶与拖拽排序、单设备隐藏、深色/浅色/跟随系统主题；一键导出/导入 `devices.json` 配置备份。
- **稳定驻留**：守护进程 + 独立采集进程 + 界面进程分离，任一进程异常可单独恢复；全屏独占或 GPU 高负载时自动降频采集，并写入带毫秒时间戳的统一日志与崩溃报告。

## 界面预览

| 浅色主面板 | 深色主面板 |
| --- | --- |
| ![浅色主面板](docs/images/main-light.png) | ![深色主面板](docs/images/main-dark.png) |

| 托盘菜单 | 已连接设备电量 |
| --- | --- |
| ![托盘菜单](docs/images/tray-menu-light.png) | ![已连接设备电量](docs/images/device-battery-menu.png) |

| 配置备份/恢复确认 |
| --- |
| ![恢复配置确认](docs/images/backup-dialog-light.png) |

## 系统要求

- Windows 10 / 11 x64
- .NET Framework 4.8（Windows 10 1903+ 通常已自带）
- 仅支持 Windows 桌面环境

## 安装与使用

### 安装版

1. 从 [Releases](../../releases/latest) 下载并运行 `DeviceBatteryTray_Setup_1.0.11.exe`。
2. 按向导选择安装目录，按需勾选“创建桌面快捷方式”“开机自动启动”。
3. 安装完成后会启动程序并打开使用说明；之后可随时在托盘右键菜单“使用说明”中再次查看。

### 便携版

1. 下载并解压 `DeviceBatteryTray-1.0.11-win-x64.zip` 到任意可写目录。
2. 直接运行 `DeviceBatteryTray.exe`（`BatteryTray.exe` 必须与它在同一目录）。
3. 也可以运行 `Install.cmd` 安装到当前用户目录 `%LOCALAPPDATA%\Programs\DeviceBatteryTray` 并创建快捷方式与开机自启。

> 从 v1.0.3 起，配置、电量历史与日志统一保存在 `%LOCALAPPDATA%\DeviceBatteryTray\data\`；旧版本地 `data\` 会在首次启动时自动复制迁移，原目录保留不动。卸载程序不会删除这些用户数据，便于重装后自动恢复。

### 常用操作

- 左键点击托盘图标：打开/收起主面板；点击面板外部任意位置自动收起。
- 托盘右键：立即刷新、查看已连接设备电量、电量与提醒、悬浮条与设备、程序设置、退出。
- 设备行拖动：调整顺序；右键设备行：重命名、置顶、隐藏、单设备阈值、电量历史。
- 底部设置区：点击“轮询间隔”分别设置前台/后台间隔；用 − / + 或点击数值设置全局低电量阈值。

## 支持设备与探测流程

1. 先由 `BatteryTray.exe` 后端尝试标准通道：Windows 蓝牙电量、BLE GATT Battery Service、HID Battery Strength、XInput、2.4G 接收器协议。
2. 再尝试本项目已适配的厂商 HID 协议：
   - 北通鲲鹏 50/70：`00FF:0003`，`02 15` 查询
   - 飞智 Vader 5S Pro（`37D7:2814`）：FFA0 协议，5 档折算并显示 ≈；充电时同样按档位估算
   - 飞智八爪鱼6（Apex 6，`37D7:2502`）：充电状态读取 10 档电量并显示 ≈，不再显示“电量不可用”
   - 盖世小鸡 G7 Pro（`3537:10B9`）：心跳 `0F F2 00`，`0x12` 报告第 35/36 字节
   - DualSense / DualSense Edge 蓝牙：读取特性报告 `0x05`，切换到 `0x31` 完整报告，读取第 54 字节
3. 仍未匹配但能识别用途的 HID 鼠标/键盘/耳机也会进入历史并显示“电量不可用”。

## 已知限制

- 2.4G 私有协议无法通用自动猜测；BatteryTray 不支持且本项目未适配的型号可能只能显示“电量不可用”。
- 蓝牙设备电量取决于 Windows 与设备的 BLE 电池服务，部分设备可能只显示“电量不可用”。
- 蓝牙设备断开后，Windows 可能移除设备；程序会用历史记录继续显示“未连接”。
- 少数 2.4G HID 设备需要管理员权限；此时面板底部会提示“部分设备需管理员权限”，可退出后以管理员身份启动。
- 当前安装程序未做代码签名，SmartScreen 可能提示未知发布者。

## 从源码构建

需要 Windows 10/11 x64、.NET Framework 4.8 自带的 `csc.exe`，以及可选的 [Inno Setup 6](https://jrsoftware.org/isinfo.php)。

```powershell
# 仅编译程序与整理 dist\DeviceBatteryTray
.\build.ps1

# 生成安装包（需要 Inno Setup 6）
.\installer\build-installer.ps1

# 运行单元测试
.\scripts\test.ps1

# 一键生成安装包、便携 zip 与 SHA256SUMS.txt（版本号读取 version.txt）
.\scripts\package-release.ps1
```

目录说明：

- `src\`：C# WinForms 源码与资源
- `tests\`：无第三方依赖的单元测试运行器
- `version.txt`：唯一版本号来源，构建时生成程序集版本信息
- `third_party\BatteryTray\`：随包分发的 BatteryTray 2.4.15 可执行文件及其许可证
- `third_party\Voltide\`：Voltide 许可证
- `installer\`：Inno Setup 安装脚本
- `scripts\package-release.ps1`：发布打包脚本
- `docs\images\`：README 界面截图

## 隐私

程序不收集遥测、不要求登录，配置、电量历史与日志仅保存在本机 `%LOCALAPPDATA%\DeviceBatteryTray\data\`。仅在自动识别外设中文名称时会请求搜索与翻译服务，且只发送设备型号/名称文本。详见 [PRIVACY.md](PRIVACY.md)。

## 第三方组件与致谢

- [BatteryTray](https://github.com/qu1ncky/BatteryTray)（MIT）：外设电量探测后端
- [Voltide](https://github.com/sdparklab/Voltide)（MIT）：HID 枚举与会话参考

本项目不是 BatteryTray 官方发行版，也不是任何外设厂商的官方软件。完整声明见 [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md)。

## 许可证

本项目代码采用 [MIT License](LICENSE)。第三方组件保留其各自原始许可证。

## 问题反馈

欢迎在 [Issues](../../issues) 反馈问题或建议。提交问题时请附上程序版本、Windows 版本、涉及的外设型号，以及 `data\app.log`（或 `data\crashes\`）中的相关日志。贡献指南见 [CONTRIBUTING.md](CONTRIBUTING.md)，版本记录见 [CHANGELOG.md](CHANGELOG.md)。