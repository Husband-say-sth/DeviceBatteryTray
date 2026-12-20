# DeviceBatteryTray

**English** | [中文](README.md)

A lightweight Windows system-tray monitor for your laptop battery and wireless peripherals — mice, keyboards, controllers, headsets, phones and more.

![Windows 10/11 x64](https://img.shields.io/badge/Windows-10%20%7C%2011%20x64-0078D6?logo=windows)
![Version 1.0.2](https://img.shields.io/badge/version-1.0.2-blue)
![License MIT](https://img.shields.io/badge/license-MIT-green)
![.NET Framework 4.8](https://img.shields.io/badge/.NET%20Framework-4.8-512BD4)

![Main panel - light theme](docs/images/main-light.png)

## Download

Grab the latest release from [Releases](../../releases/latest):

- **Installer (recommended)**: `DeviceBatteryTray_Setup_1.0.2.exe` — choose install folder, desktop shortcut and auto-start; includes an uninstaller.
- **Portable**: `DeviceBatteryTray-1.0.2-win-x64.zip` — extract and run `DeviceBatteryTray.exe`.
- **Checksums**: `SHA256SUMS.txt` — verify with `certutil -hashfile <file> SHA256`.

> The binaries are not code-signed yet, so Windows SmartScreen may show "Unknown publisher". Verify the file came from this repository's Releases, then choose **More info → Run anyway**.

## Highlights

- **Laptop + peripherals in one place**: fixed laptop battery card on top, with connected / disconnected / hidden tabs below for every recorded device.
- **Connection-aware readings**: distinguishes Bluetooth, 2.4 GHz receivers and wired devices; shows battery level, charging state or "unavailable".
- **Separate foreground / background polling**: 60 s while the panel is open and 600 s while hidden by default, configurable from 1 to 86400 seconds.
- **Low battery and status alerts**: global and per-device thresholds, full-charge and disconnect alerts, quiet hours. Alerts are custom-drawn, require no Windows notification permission, and never play sounds.
- **History and runtime estimate**: 7 days of local samples with 24-hour / 7-day charts and a remaining-runtime estimate.
- **Desktop battery bar**: draggable, adjustable opacity, mini mode, selectable devices; double-click toggles the main panel.
- **Tray quick device menu**: right-click the tray icon to open a "Connected device battery" submenu; low-battery devices are highlighted, and clicking one opens the panel on that device.
- **Personalization and backup**: Chinese name lookup, Chinese/English display switch, rename, pin and drag-to-reorder, hide devices, light/dark/system theme, and one-click export/import of `devices.json` settings.
- **Resilient background monitoring**: guard, collector and UI run as separate roles; full-screen exclusive or high-GPU-load sessions automatically lower polling frequency; millisecond logs and crash reports are written locally.

## Screenshots

| Light | Dark |
| --- | --- |
| ![Light main panel](docs/images/main-light.png) | ![Dark main panel](docs/images/main-dark.png) |

| Tray menu | Connected devices battery |
| --- | --- |
| ![Tray menu](docs/images/tray-menu-light.png) | ![Connected device battery menu](docs/images/device-battery-menu.png) |

| Backup / restore confirmation |
| --- |
| ![Restore confirmation](docs/images/backup-dialog-light.png) |

## Requirements

- Windows 10 / 11 x64
- .NET Framework 4.8 (usually preinstalled on Windows 10 1903+)
- Windows desktop only

## Install and use

1. Download `DeviceBatteryTray_Setup_1.0.2.exe` from [Releases](../../releases/latest) and follow the wizard.
2. Or extract `DeviceBatteryTray-1.0.2-win-x64.zip` and run `DeviceBatteryTray.exe` directly (`BatteryTray.exe` must stay in the same folder).
3. Left-click the tray icon to toggle the panel; clicking anywhere outside the panel hides it. Right-click for refresh, device battery shortcut, alerts, floating bar, settings and exit.
4. Drag device rows to reorder; right-click a device to rename, pin, hide, set a per-device threshold or open battery history.

## Supported devices

The bundled `BatteryTray.exe` backend tries standard channels first: Windows Bluetooth battery, BLE GATT Battery Service, HID Battery Strength, XInput and 2.4 GHz receiver protocols. DeviceBatteryTray adds vendor HID queries for BEITONG Kunpeng 50/70, Flydigi Vader 5S Pro, GameSir G7 Pro and DualSense / DualSense Edge over Bluetooth. Other recognizable mice, keyboards and headsets still appear in history and may show "battery unavailable".

## Known limitations

- Proprietary 2.4 GHz protocols are not universally auto-detectable; unsupported models may show "battery unavailable".
- Bluetooth readings depend on the device's BLE battery service and Windows support; some devices expose no percentage.
- A few 2.4 GHz HID devices require running the app as administrator.
- The installer is not code-signed yet, so SmartScreen may warn about an unknown publisher.

## Build from source

Requires Windows 10/11 x64, .NET Framework 4.8 `csc.exe`, and optionally Inno Setup 6.

```powershell
.\build.ps1
.\installer\build-installer.ps1
.\scripts\package-release.ps1 -Version 1.0.2
```

## Privacy

No telemetry, no account. Settings, battery history, logs and crash reports stay under the app's local `data\` folder. Network access happens only for optional Chinese device-name lookup and translation, sending only the device model/name text. See [PRIVACY.md](PRIVACY.md).

## Third-party credits

- [BatteryTray](https://github.com/qu1ncky/BatteryTray) (MIT): peripheral battery backend
- [Voltide](https://github.com/sdparklab/Voltide) (MIT): HID enumeration reference

This project is not an official BatteryTray release and is not affiliated with any peripheral vendor. See [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).

## License

[MIT](LICENSE), with third-party components remaining under their original licenses.