# Third-Party Notices

RemoteMate Community is a GPL-3.0-only fork of Remote Buddy for Windows. The notices below originate from the upstream distribution. The matching application source must accompany this preview when distributed. See NOTICE.md for modifications and scripts/windows-source-dependencies.json for the upstream SDK and driver source revisions. The upstream project is available at:
<https://github.com/zfdang/remote-buddy-windows>

---

## 1. CommunityToolkit.Mvvm

- **Source:** <https://github.com/CommunityToolkit/dotnet>
- **Version:** 8.4.0
- **License:** MIT

```text
The MIT License (MIT)

Copyright (c) .NET Foundation and Contributors
All rights reserved.

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

---

## 2. .NET and Windows Desktop Runtime

The self-contained Windows release includes Microsoft.NETCore.App.Runtime and Microsoft.WindowsDesktop.App.Runtime. The original license files from those runtime packs and the .NET runtime third-party notices are in `licenses/dotnet`. The WPF third-party notices are preserved from the matching upstream WPF tag. The current 10.0.15 notice in this repository comes from [dotnet/wpf v10.0.15](https://github.com/dotnet/wpf/tree/5961b581c906478ff6de63dc83090bbd4e9a5d9e). Update the versioned WPF notices when updating the runtime pack.

See [Microsoft's Windows .NET license information](https://github.com/dotnet/core/blob/main/license-information-windows.md) for the terms that apply to the bundled Microsoft native components.

---

The Windows build also resolves Microsoft.Windows.SDK.NET.Ref 10.0.19041.57, including Microsoft.Windows.SDK.NET.dll and WinRT.Runtime.dll. The package points to the [Windows SDK terms](https://aka.ms/WinSDKLicenseURL). The MIT license of a source project alone does not establish redistribution rights for every file in an SDK pack. Consult [DISTRIBUTION.md](DISTRIBUTION.md) before considering a binary release.

## 3. NAudio (NAudio.Wasapi & NAudio.Core)

- **Source:** <https://github.com/naudio/NAudio>
- **Version:** 22.0.0 / 2.2.1
- **License:** MIT

```text
MIT License

Copyright (c) 2020 Mark Heath and Contributors
© Mark Heath 2022 (NAudio.Wasapi 22.0.0)
© Mark Heath 2023 (NAudio.Core 2.2.1)

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

---

## 4. Virtual Audio Device (VB-CABLE)

VB-CABLE Virtual Audio Device is developed and copyrighted by Vincent Burel / VB-Audio Software (<https://vb-audio.com/Cable/>).

VB-CABLE is not included. Only when a user requests installation, RemoteMate Community retrieves Pack 46 from the official VB-Audio download host, checks the SHA-256 digest and opens the vendor installer. No third-party mirror is used. VB-CABLE is available under [VB-Audio's own license terms](https://vb-audio.com/Services/licensing.htm).

## HIDMaestro, usbip-win2 and DsHidMini

- **HIDMaestro 2.3.0 (MIT):** [matching source archive](https://github.com/hifihedgehog/HIDMaestro/archive/refs/tags/v2.3.0.tar.gz) and [binary release](https://github.com/hifihedgehog/HIDMaestro/releases/tag/v2.3.0).
- **usbip-win2 0.9.8.1 (BSD-2-Clause):** [matching driver source](https://github.com/vadimgrn/usbip-win2/archive/refs/tags/v.0.9.8.1.tar.gz) and [signed driver release](https://github.com/vadimgrn/usbip-win2/releases/tag/v.0.9.8.1). The SDK also identifies the exact ARM64 build in its accompanying notes.
- [DsHidMini](https://github.com/nefarius/DsHidMini) (BSD-3-Clause) is credited in HIDMaestro’s notices for its DualShock profile. Retain the notice, disclaimer and non-endorsement condition.
- The local package includes the SDK's unmodified license and third-party notices in the `licenses` directory. RemoteMate Community explicitly selects the USB/IP backend for the Doubao and Chatterfly voice-shortcut virtual keyboard.

---

## 5. Frida Gadget

- **Source:** <https://github.com/frida/frida> (tag `17.15.3`, release asset `frida-gadget-17.15.3-windows-x86_64.dll.xz`; see upstream repository for source tarball and Windows build instructions)
- **Version:** 17.15.3 (Windows x86_64)
- **License:** wxWindows Library Licence, Version 3.1 (GNU LGPL v2.0 or later with the wxWindows exception `WXEXCEPTION`, see `licenses/Frida-17.15.3-COPYING.txt`)
- Remote Buddy fetches the official `frida-gadget-17.15.3-windows-x86_64.dll.xz` release asset at build time, verifies its SHA-256 digest (`B566D70189B6D551AD8F4E0BEA24DE08A3D4C0F559BB35B2BDB67D45182240C2` compressed; `6FCA4007B2284C765A6C15C967A741F536B5865BF83867326A54029A3B752748` extracted), and ships the verified binary at `RemoteBuddyHidTap.dll` for per-device HID report interception inside `WUDFHost.exe`.


## 6. Artwork and tooling

The application icon, device diagrams and quick guides are generated from guide/resources.cjs and guide/quick.cjs under GPL-3.0-only. Compatibility resource names may include “Photo” even for drawings. The generator uses [@resvg/resvg-js 2.6.2](https://github.com/thx/resvg-js) (MPL-2.0) during development only. The source and packages do not contain its executable code or font files. Rendered labels use locally installed fonts. Product names identify compatible equipment or software only.
