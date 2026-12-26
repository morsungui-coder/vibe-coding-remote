![Vibe Coding Tools · Vibe Remote](guide/cover.png)

# Vibe Remote · Vibe Coding 语音遥控器

[English](README.en.md) · [下载源码](https://github.com/morsungui-coder/vibe-coding-remote/releases/tag/v0.1.0-preview.2) · [在 Windows 上构建](BUILD.md) · GPL-3.0-only

**拿起遥控器，放下键盘。** 用 Chromecast 语音遥控器控制 Windows 上的 AI 编程工具。按住语音键口述需求，松开后检查文字，用方向键移动鼠标，按返回键发送 Enter。语音转写由你选择的听写软件完成。

**Vibe Coding Tools** · [Vibe Ledger](https://github.com/morsungui-coder/vibe-coding-ledger) — 查看 Codex 用量、缓存命中率和 API 等值费用。

**当前仅发布源码。** 请按[构建说明](BUILD.md)在 Windows 上生成本地安装包。GitHub 的 Download ZIP 是源代码，不能直接运行。下文的 MSI 和 ZIP 指本地构建产物。请先阅读[分发复核](DISTRIBUTION.md)与[权限说明](PRIVACY.md)。

![Chromecast 遥控器键位与双模式速查](guide/RemoteMateGuide.png)

原名 RemoteMate Community。为兼容原有配置，程序文件名仍为 `RemoteMate.Community.exe`。

## 先确认设备

- 本版预设面向 **Chromecast Voice Remote G9N9N**，需要 Windows x64、蓝牙低功耗支持和可配对的遥控器。相同蓝牙名称的第三方遥控器可能采用不同协议。其他型号沿用上游支持范围，未逐一验证。
- 鼠标和键盘操作不要求安装语音软件。听写需要 [VB-CABLE](https://vb-audio.com/Cable/) 和支持全局快捷键的听写工具。Codex 是一个可选示例。
- 这是基于 [Remote Buddy Windows](https://github.com/zfdang/remote-buddy-windows) 的独立社区修改版。与其他版本共享设备互斥锁，使用前请从托盘退出其他版本。社区版不会自动退出或升级其他版本。

## 安装与第一次使用

1. 选择 MSI 或 ZIP 其中一种。MSI 安装到 Program Files，在开始菜单创建 **Vibe Remote**。ZIP 请完整解压到单独目录，保留配套 DLL 和许可证。预览包未签名，请先核对发布者与校验值。安装程序不注册开机任务、不安装驱动，也不自动启动应用。
2. 在 Windows 蓝牙设置中添加设备，同时按住遥控器的返回和主页键，等灯闪烁后选择 Chromecast Remote。已配对的设备可以直接使用。
3. 打开 **RemoteMate.Community.exe**。首次运行向导会引导你选择设备、输入工具和快捷键。仅想用鼠标时可以先跳过语音配置，在主界面添加设备。
4. 用方向键移动指针，按 OK 左击，短按主页右击，长按主页发送 Esc。短按输入源键切换鼠标与键盘模式，双击显示速查图，再按一次关闭。单击等待约 300 毫秒判断双击。每次启动默认鼠标模式。
5. 在记事本先试静音键是否只执行 Tab。若同时静音或主页键打开网页，请停止测试并查看下方的权限说明。

## 按住说话

在接收语音的软件中将麦克风设为 **CABLE Output**，把全局按住听写设为与社区版相同的快捷键。默认选用自定义工具 **Ctrl + F8**。可在向导或输入工具设置中选择其他预设或修改快捷键。普通应用的音频输出请继续使用耳机或扬声器。

以 Codex 为例，启用其全局按住听写，先在空白文本框中测试。按住语音键说话，松开后核对文字。短按返回会发送 Enter，部分软件会直接发出消息。遥控器不会自动登录或启动听写工具。

## 权限和隐私

普通权限下可启动应用。为避免 Windows 同时执行原始媒体键，上游按键接管功能可能需要管理员权限，并使用随包附带的 Frida Gadget 与 Windows 设备宿主交互。某些输入工具还需要额外的虚拟键盘驱动。请先阅读 [权限和隐私说明](PRIVACY.md)，仅在了解这些行为后启用。遇到系统安全提示时不要关闭防护。

社区版独立使用 `%APPDATA%\RemoteMateCommunity`。默认关闭诊断日志和登录自启。“通用 → 启动与窗口”中的登录启动仅适用于当前账户，不申请自动提权。应用不等待特定网络，也不会安排其他应用的启动顺序。

## 常见问题

| 现象 | 处理办法 |
| --- | --- |
| 原始动作和映射动作同时出现 | 退出其他版本，检查“权限与驱动”中的设备接管状态。普通权限下可能不完整。若刚切换版本，保存工作后重启 Windows 再试。 |
| 有音量但没有文字 | 对比两端快捷键和按住模式，确认输入框有焦点、听写软件正在运行、麦克风选中 CABLE Output。 |
| 双击不弹图 | 确认型号为 G9N9N，输入源单击为 F24、双击未自定义。也可右键托盘图标打开速查图。 |
| 改过键位后图示不一致 | 图示展示默认预设。OK 和方向键使用直通，主页短按 F23，输入源短按 F24。重置前先备份个人配置。 |

卸载前先关闭社区版登录启动并从托盘退出。MSI 版可在 Windows 应用设置中卸载，ZIP 版可移除解压目录。用户配置与单独安装的音频设备会保留。

## 开发和许可

参阅 [构建与测试](BUILD.md)、[修改记录和上游来源](NOTICE.md)、[第三方声明](THIRD_PARTY_NOTICES.md) 与 [GPL v3 全文](LICENSE)。本预览版仍需在独立 Windows 设备上验证完整安装、卸载和蓝牙语音流程。
