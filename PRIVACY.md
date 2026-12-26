# 权限和隐私 · Privacy and permissions

## 使用前

- **按键和蓝牙**。程序读取已配对设备状态与按键，用于键位映射、鼠标和语音。原项目的独占按键接管可能需要管理员权限，涉及 Windows 设备宿主与 Frida Gadget。选择特定输入工具后可能需要虚拟键盘驱动。安装前请确认来源和用途。请勿在不允许此类操作的受管设备上使用。
- **收音**。默认按住语音键收音。程序将音频送至虚拟音频设备，识别由用户选择的听写应用完成。请检查接收应用的网络、录音与保留设置。任何已获授权并选择该音频设备的应用都可能接收音频。
- **本机数据**。社区版的配置、常用语、指针偏好和可选日志放在 `%APPDATA%\RemoteMateCommunity`。配置可含设备标识、快捷键、应用路径和自定义内容。首次使用默认关闭诊断日志。启用时，日志可包含蓝牙地址、键码、时间及应用名。不要公开原始日志、系统文件、配置或截图中的个人信息。
- **联网**。登录启动不依赖网络。点击外部链接、获取驱动或安装音频工具时可能访问第三方站点。听写应用可能联网。社区版不启用上游自动更新或自动发布流程。
- **退出与删除**。先关闭登录启动，再从托盘退出。卸载不删除个人设置。需要删除时请核对上述社区版目录并先备份。单独安装的音频设备和驱动由用户管理。

## English

The app reads paired Bluetooth devices and maps remote input. Exclusive key handling can require administrator rights and uses the upstream Frida Gadget component with the Windows device host. Some optional input tools require a virtual keyboard driver. Review these requirements and your organization's rules first.

The default preset sends audio through the selected virtual device while you hold the voice button. Other authorized applications using that input can receive it. Your speech application determines transcription, network use and retention.

Community data is stored under `%APPDATA%\RemoteMateCommunity`. Profiles can contain device IDs, shortcuts, phrases and app paths. Diagnostics are opt-in for new profiles. Logs may contain device identifiers, timing, key codes and app names. Share only a minimal redacted description of the issue. Do not attach raw logs, profiles or system files.

Sign-in startup does not require network access. Following links or acquiring optional software can contact third-party servers. Upstream automatic updates and publication workflows are disabled. Turn off login startup and exit from the tray before uninstalling. Removing the app leaves the profile and separately installed drivers in place.
