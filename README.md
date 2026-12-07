# PeriGuard — 零臃肿无线鼠标/键盘电量监控 & 老鼠标救星

[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)
[![Windows 10/11](https://img.shields.io/badge/Platform-Windows%2010%2F11%20x64-blue.svg)](#快速开始)
[![Zero Dependencies](https://img.shields.io/badge/Binary-~40KB%20Native%20WinForms-brightgreen.svg)](#快速开始)

> **彻底摆脱 1.5 GB 内存的雷云（Synapse）、臃肿的罗技 G HUB 和华硕奥创（Armoury Crate）！**
> 单个 **~40 KB** 原生轻量程序，直连底层 USB HID 协议同时监控 **Razer 雷蛇、Logitech 罗技、ASUS ROG 华硕、通用蓝牙鼠标/键盘** 的实时电量与电压，并自带 **“按住滚轮中键 = 左键拖动”** 与 **“左右键微动老化防抖”**。

---

## 核心特性

### 1. 多品牌无线鼠标 & 键盘原生 HID 实时电量（无需官方驱动套件！）
直接调用 Windows `hid.dll` / `setupapi.dll` 与设备固件通信，**无需管理员权限**，支持：
* **Razer 雷蛇（`VID_1532`）**：原生 90 字节 USB HID Feature Report（`tx=0x1F/0xFF/0x3F`，指令 `0x07/0x80` 电量 + `0x07/0x84` 充电状态），完美支持 **Mouse Dock Pro（`0x00A4`）**、HyperPolling 接收器、巴塞利斯蛇 / 毒蝰 / 炼狱蝰蛇 / 雷蛇无线键盘等。
* **Logitech 罗技（`VID_046D`）**：原生 **HID++ 2.0** 长包协议，自动扫描全部 LIGHTSPEED / Bolt / Unifying 接收器槽位，自动识别设备型号与类型（鼠标/键盘），同时支持 **`0x1004` Unified Battery**、**`0x1000` Battery Status** 与 **`0x1001` Battery Voltage（实测电芯电压 `mV` + LiPo 放电曲线 + 历史峰值电压跟踪）**。
* **ASUS ROG 华硕（`VID_0B05`）**：原生 64 字节厂商 HID 协议（支持 **ROG Omni Receiver `0x1ACE`** 双通道独立轮询以及单设备 ROG 无线接收器），解析 **`0x12 0x01`（无线键盘 1% 精度电量 + 实时电芯电压 `mV`）** 与 **`0x12 0x07`（无线鼠标电量）**。
* **通用蓝牙鼠标 / 键盘**：通过 Windows PnP 属性 `DEVPKEY_Device_BatteryLevel` 自动读取任何标准 BLE GATT 无线键盘/鼠标（Keychron、Apple、Microsoft、VGN、ATK 等）。

### 2. 高清彩色数字托盘图标（Hard Disk Sentinel 风格）
* 支持 **单设备独立大数字色块图标**（绿 = 雷蛇、蓝 = 罗技、橙红 = ASUS ROG、紫 = 蓝牙，充电变金黄，低于 `15%` 变红并弹窗提醒），瞄一眼任务栏就能同时看清全部无线设备电量；也可在控制面板一键切换为 **单合一紧凑图标**。
* 左键点击任意托盘图标或双击桌面快捷方式，立即呼出深色现代化控制面板，查看所有设备电量条、实时电压 `mV`、历史满电峰值电压与出厂参考容量。

### 3. 老鼠标微动老化软件救星（基于 Windows Raw Input 精准区分每只物理鼠标！）
* **按住滚轮中键 = 左键拖动（不破坏正常中键点击！）**：
  * 短按滚轮中键（`< 170ms` 且移动 `≤ 5px`）：照常触发标准中键点击（浏览器开/关标签页完全无损）；
  * 按住滚轮中键超过 `170ms` 或按下即移动超过 `5px`：自动接管为**按住左键拖动**，松开即释放左键！
  * 支持按厂商精准限定（例如**仅对罗技鼠标生效**，完全不干扰雷蛇鼠标），或对全部鼠标生效。
* **左右键微动软件防抖**：
  * 专门针对老鼠标（如欧姆龙 50M 微动氧化）按住拖动断触与单点变双击问题，自动吞掉 `42ms` 内微动回弹假断触和 `55ms` 内松手误连击。

---

## 快速开始

### 方式一：本地零依赖一键编译运行（推荐）
Windows 10 / 11 系统自带 `.NET Framework 4.x` 编译器 `csc.exe`，**不需要安装 Visual Studio 或 .NET SDK**：
1. 下载本仓库（**Code → Download ZIP** 解压，或 `git clone`）。
2. 双击 **`Build.bat`**（或在 PowerShell 中运行 `.\Build.ps1 -CreateDesktopShortcut -EnableAutoStart -RunAfterBuild`）：
   * 自动编译出独立单文件 `PeriGuard.exe`（仅 ~40 KB）；
   * 自动创建桌面快捷方式与开机自启；
   * 立即打开控制面板！

### 方式二：GitHub Actions 自动构建产物
点击本仓库顶部 **Actions → Build PeriGuard** 即可直接下载最新 CI 自动编译的 `PeriGuard.exe`。

---

## 关于“无线鼠标/键盘能否读取最大电池容量（mAh）”
与笔记本电脑智能电池（SMBus/ACPI `FullChargeCapacity`）不同，绝大多数无线鼠标与键盘的 MCU **并不会通过 USB HID 协议暴露“当前最大容量 mAh”或“循环次数”寄存器**，仅上报实时百分比 `%` 和/或电芯实时电压 `mV`。

为此，PeriGuard 在控制面板中提供两项实用参考：
1. 常见型号的**出厂标称容量参考（mAh）**；
2. 对支持实时电压的设备（如罗技 HID++ `0x1001`、华硕 ROG `0x12 0x01`），自动持久化记录**历史最高满电电压（`Peak mV`）**，便于对比新电池满电水平（`~4180–4200 mV`）直观评估电池衰减情况。

---

## 常见问题
1. **为什么启动后任务栏右下角没直接看到图标？**
   Windows 11 默认会把新程序的托盘图标收进右下角折叠箭头 **`^`** 里。点一下控制面板里的 **“固定托盘图标不折叠”**（或进入 `设置 → 个性化 → 任务栏 → 其他系统托盘图标`）把 `PeriGuard` 打开即可常驻显示。
2. **开机自启后无法对“管理员窗口”（如任务管理器）进行中键拖动？**
   受 Windows UIPI 安全隔离限制，普通权限进程无法向管理员提权窗口发送模拟输入；如需在管理员窗口内同样使用中键拖动，以管理员权限运行 `PeriGuard.exe`（或创建带“最高权限”的登录计划任务）即可。

---

## 开源协议
本项目采用 [MIT License](LICENSE) 开源，100% 明文 C# 源码，无遥测、无联网、无第三方闭源依赖。
