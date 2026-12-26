# 构建与测试 · Building Vibe Remote

## Windows x64

Vibe Remote builds as Vibe-Remote-0.1.0-preview.2-Windows-x64.zip and optionally .msi. The executable remains RemoteMate.Community.exe for compatibility. These local builds are outside the public source-only release.

使用 Windows、PowerShell 7、.NET SDK 10.0.404（见 global.json）和带 lzma 的 Python 3 或 xz。制作 MSI 另需 Windows x64 CPython 3.12 和 py 启动器。安装包脚本使用该版本自带的 msilib。首次在线构建会从 NuGet 和上游发行页获取依赖，平台项目会校验固定的依赖摘要。已提交的速查图可以直接编译，日常构建不需要 Node.js。

Run the following from the repository root with PowerShell 7. Use a fresh output directory on each run. The SDK version is pinned. The MSI step requires 64-bit CPython 3.12 on Windows. Newer Python versions may omit msilib.

~~~powershell
pwsh -NoProfile -File .\scripts\package.ps1 -OutputDirectory .\dist\preview-2 -Msi
~~~

只构建 ZIP 时去掉最后的 -Msi。只有已完成同一环境的还原时才用 -NoRestore。输出目录根部为候选包，work- 开头的目录含测试报告和临时文件，不应发布。脚本不安装软件或推送到远端。MSI 内部数字版本为 0.1.2，程序预览版标识为 0.1.0-preview.2。以后制作 MSI 时应递增数字版本，并在独立机器上检查升级。

The script runs the selected configuration, gesture, UI model and voice tests, publishes a self-contained x64 build and opens the Chinese and English layouts offscreen. The smoke checks exit before Bluetooth, tray startup and the single-instance handoff. They do not validate pairing, microphone routing or transcription. The optional MSI step checks cabinet file hashes, the shortcut and the absence of custom actions. Do not distribute temporary folders or raw TRX files.

## 速查图 · Guides

The PNGs in guide are documentation assets. The identical copies under src/RemoteBuddy.App/Resources are compiled into the app. To regenerate after editing guide/quick.cjs, use Node.js with Microsoft YaHei and Segoe UI installed on Windows. Font files are not included.

~~~powershell
Push-Location guide
npm ci --ignore-scripts
node quick.cjs
node quick.cjs en
node resources.cjs
foreach ($suffix in '', '.en') {
    Copy-Item "guide$suffix.png" "RemoteMateGuide$suffix.png"
    Copy-Item "guide$suffix.png" "..\src\RemoteBuddy.App\Resources\RemoteMateGuide$suffix.png"
}
Pop-Location
~~~

## 首次验证 · First-run verification

在一台没有其他遥控器应用运行的 Windows x64 电脑上分别验证 MSI 和 ZIP。检查向导、配对、鼠标与键盘、双击速查、长按语音、断开重连、自启开关与卸载。启用登录启动前先确认账户和安装位置。关闭自启后再移动目录或卸载。普通权限下先检查静音键是否只触发 Tab。若系统原动作也触发，请查阅 PRIVACY.md。

Use [the release checklist](RELEASE_CHECKLIST.md) from the source repository for manual checks. Run the source audit from a local Git checkout with the intended changes staged. Copy binaries and matching source together only after the remaining release checks pass. The internal application assembly retains its upstream name for resource lookup.
