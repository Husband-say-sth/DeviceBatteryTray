# 隐私说明

DeviceBatteryTray（外设电量）以本地运行、最小化联网为原则，不提供账号系统，也不收集遥测或使用统计。

## 保存在本机的数据

以下数据保存在 `%LOCALAPPDATA%\DeviceBatteryTray\data\`（便携版与安装版均如此）：

> 从旧版本升级时，程序会在首次启动时把安装目录下旧 `data\` 中的 `devices.json`、`history.json` 与 `crashes\` 复制到新位置，旧目录保留不动。卸载程序不会删除新位置中的用户数据。

- `devices.json`：设备名称、自定义名称、连接方式、隐藏/置顶/排序、低电量阈值、主题、轮询间隔、悬浮条设置等配置与历史设备记录
- `history.json`：最近 7 天的设备电量采样（用于电量历史与续航估算）
- `app.log`、`collector-latest.json`、`collector-request.json` 等运行与诊断文件
- `crashes\`：程序异常时的崩溃报告（最多保留最近 20 份）

程序不会主动把配置、设备历史、日志或崩溃报告上传到任何服务器。

此外，Windows 会保存程序写入的少量系统设置：开机自启注册表项（`HKCU\Software\Microsoft\Windows\CurrentVersion\Run`）、开始菜单/桌面快捷方式，以及任务栏托盘图标设置。

## 何时会联网

当程序需要识别外设的中文名称时（首次遇到新设备、点击“重新联网获取中文名称”等），会使用设备的型号/名称文本发起网络请求：

- 搜索入口：搜狗移动搜索（`m.sogou.com`）、夸克搜索（`quark.sm.cn`）、360 搜索（`m.so.com`）
- 在线翻译：MyMemory Translation API（`api.mymemory.translated.net`）

这些请求仅用于查询品牌与翻译设备名称，不包含笔记本电量、外设电量、配置或使用记录。查询结果会缓存到本机 `devices.json`，之后无需重复联网。若设备已有内置匹配名称或已缓存名称，通常不会触发联网。

上述第三方搜索与翻译服务由其运营方独立提供，适用各自的隐私政策。离线或网络不可用时，程序仍可正常显示电量，仅中文品牌识别能力受限。

## 删除数据

退出程序后删除 `%LOCALAPPDATA%\DeviceBatteryTray\data\` 文件夹即可清除本机配置、历史与日志。卸载程序不会自动删除这些数据，重装后会自动恢复。