# 第三方组件与许可声明

本项目（DeviceBatteryTray / 外设电量）使用或再分发以下开源组件。各组件仍适用其原始许可证，本项目不对其重新授权。

## BatteryTray

- 项目地址：https://github.com/qu1ncky/BatteryTray
- 版本：2.4.15（随本项目分发 `BatteryTray.exe` 后端）
- 许可证：MIT
- 本项目用途：Windows 蓝牙 / BLE / HID / XInput / 2.4G 外设电量探测后端（`--dump`）
- 许可与声明原文：
  - [`third_party/BatteryTray/LICENSE`](third_party/BatteryTray/LICENSE)
  - [`third_party/BatteryTray/THIRD_PARTY_NOTICES.md`](third_party/BatteryTray/THIRD_PARTY_NOTICES.md)
  - [`third_party/BatteryTray/THIRD_PARTY_LICENSES.md`](third_party/BatteryTray/THIRD_PARTY_LICENSES.md)

## Voltide

- 项目地址：https://github.com/sdparklab/Voltide
- 许可证：MIT
- 本项目用途：参考其中的 HID 枚举与会话处理思路，并保留原始许可
- 许可原文：[`third_party/Voltide/LICENSE.txt`](third_party/Voltide/LICENSE.txt)

## 说明

- 本项目不是 BatteryTray 官方发行版，也不是任何外设厂商的官方软件。
- 厂商 HID 电量探测协议仅用于设备互操作；相关产品名称、商标归各自所有者所有。
- 分发安装包和便携包时，请保留本文件及 `third_party` 下对应许可证文件。