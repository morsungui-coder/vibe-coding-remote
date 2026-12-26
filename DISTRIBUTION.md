# 分发复核 · Distribution review

**2026-12-27 · RemoteMate Community 0.1.0-preview.1 · 仅发布源码**

本次范围是本仓库的源文件、测试、文档、生成脚本及其图示。GitHub 自动生成的源码归档与可安装的 Windows 软件包用途不同。仓库不包含驱动、第三方 DLL、运行库、字体、语音软件、凭据或本机设置。下列结论基于本次依赖版本与当前打包方式，升级后应重新核对。

## 源码

- **上游代码**。以 [Remote Buddy Windows 8da4db4](https://github.com/zfdang/remote-buddy-windows/tree/8da4db4632d99b14268c0a85d5b87cd09b0c6fa1) 为基线。保留原有版权行和 [GPL-3.0-only 全文](LICENSE)，在 [NOTICE](NOTICE.md) 写明修改和日期。关于页标出许可、修改版身份及无担保说明。再发布修改版时请检查 GPL 第 4、5 条，分发目标代码时还要检查第 6 条。
- **图示**。应用图标和各机型示意图由 [resources.cjs](https://github.com/morsungui-coder/RemoteMate-Community/blob/main/guide/resources.cjs) 根据按键坐标生成，速查图由 [quick.cjs](https://github.com/morsungui-coder/RemoteMate-Community/blob/main/guide/quick.cjs) 生成。保留兼容资源名，未沿用上游照片与应用图标。按键位置用高亮圆点表示，产品名称仅说明兼容性。字体只渲染为图片，不附带字体程序。参阅 [Microsoft 字体问答](https://learn.microsoft.com/en-us/typography/fonts/font-faq)。
- **外部工具**。构建脚本与依赖清单公开。测试框架、Node 渲染器、Python 和 SDK 需另行取得。未打包测试工具、依赖缓存或第三方软件安装器。用户主动安装 [VB-CABLE](https://vb-audio.com/Cable/) 时只从厂商 HTTPS 站点下载并核验摘要，安装和使用另受[厂商许可](https://vb-audio.com/Services/licensing.htm)约束。

## 构建后的组件

依据应用依赖清单、NuGet 元数据、上游授权文本和本地打包内容整理。条款全文和链接见 [第三方声明](THIRD_PARTY_NOTICES.md)，SDK 与驱动源码版本见 [依赖清单](https://github.com/morsungui-coder/RemoteMate-Community/blob/main/scripts/windows-source-dependencies.json)。

| 组件 | 核对结果与分发要求 |
| --- | --- |
| CommunityToolkit.Mvvm 8.4.0、NAudio.Core 2.2.1、NAudio.Wasapi 22.0.0 | 包元数据为 MIT。保留许可和版权声明。Wasapi 的 22.0.0 是实际解析版本。 |
| HIDMaestro.Core 2.3.0 | MIT。保留 SDK 的完整 LICENSE 和 THIRD-PARTY-NOTICES。后者涵盖 usbip-win2 0.9.8.1 的 BSD-2-Clause 和 DsHidMini 的 BSD-3-Clause，注意署名、免责声明和不得暗示背书的要求。 |
| Frida Gadget 17.15.3 | [wxWindows Library Licence 3.1](https://github.com/morsungui-coder/RemoteMate-Community/blob/main/licenses/Frida-17.15.3-COPYING.txt) 含二进制例外。构建校验压缩包与原 DLL 的 SHA-256，复制时改名为 RemoteBuddyHidTap.dll。例外不能代替对该发行文件内其他依赖的检查。 |
| Microsoft.Windows.SDK.NET.Ref 10.0.19041.57 | 微软 [REDIST 清单](https://learn.microsoft.com/en-us/legal/windows-sdk/redist#microsoftwindowssdknetref) 列出了 Microsoft.Windows.SDK.NET.dll 与 WinRT.Runtime.dll，允许在指定条件下随使用 WinRT 的应用分发未修改文件。另见 [SDK 条款](https://aka.ms/WinSDKLicenseURL)。 |
| .NET Core 和 Windows Desktop 10.0.15 | 保留运行库、WPF 及第三方声明。微软在 [Windows .NET 许可说明](https://github.com/dotnet/core/blob/main/license-information-windows.md) 单列部分原生组件和单文件宿主，另受 [.NET Library License](https://dotnet.microsoft.com/en-us/dotnet_library_license.htm) 等条款约束。 |

## 二进制发布前

1. 按最终打包文件核验 SDK 和运行库组件是否保持原样，复核终端条款、版权标识、赔偿条款与 GPL 对再分发附加限制的要求。把各组件的许可范围说明清楚，不能用一个 GPL 标签代替。若无法满足相应条件，继续仅提供源码。
2. 逐项核实 Frida 发行文件及驱动依赖的随附声明，确定需要提供哪些源码、构建脚本与许可。保留对应版本的应用源码和可用的获取方式。不要将依赖版本表或链接单独视为已满足所有源码义务。
3. 按[发布检查清单](RELEASE_CHECKLIST.md)完成独立 Windows 设备测试，核实签名状态及包摘要。不要上传日志、设备报告、系统文件或本地构建目录。

## English summary

This is a **source-only preview**. The modified application is licensed under GPL-3.0-only. See [NOTICE](NOTICE.md) for the upstream revision, dates and changes. Device diagrams and guides are generated from the included scripts. No font binaries, drivers, runtime packs, speech tools or VB-CABLE installers are in the repository. The SDK redistributable list covers the two WinRT libraries under conditions. Before publishing installers, verify the Microsoft terms for the exact bundled files, third-party notices for embedded components, applicable corresponding-source obligations and clean-machine tests. The packaging script is for local validation and does not publish a release.
