# Vibe Remote · 0.1.0-preview.2

Vibe Remote is the Vibe Coding Tools edition of RemoteMate Community. The 2026-12-27 update changes branding, links, guides and package names. Existing configuration paths, executable identity and startup settings are preserved.

Modified 2026-12-26 through 2026-12-27. Licensed under GNU GPL version 3 only (SPDX GPL-3.0-only). This independent Windows fork is distributed without warranty.

Based on [zfdang/remote-buddy-windows](https://github.com/zfdang/remote-buddy-windows/tree/8da4db4632d99b14268c0a85d5b87cd09b0c6fa1), tag v26-12-25.548, commit `8da4db4632d99b14268c0a85d5b87cd09b0c6fa1`. Copyright (C) 2026 Remote Buddy Contributors. Original source headers and notices are retained. This is an independent project. References to other products describe compatibility and do not imply endorsement.

## Changes in this preview

- Integrated the G9N9N two-mode pointer, click and drag controls, optional drag lock, speed setting, mode indicator and illustrated guide. Input double-tap opens the guide and one tap closes it without switching modes.
- Added a fresh-device preset, bilingual guide assets and labels. Retained the upstream Bluetooth, audio, first-run wizard and selectable input tools.
- Added separate Community settings and current-user opt-in startup. Disabled upstream self-update entry points and removed automatic publishing workflows. On conflict, the Community build leaves the existing process running.
- Added configuration, gesture and preset tests, build instructions, offline checks, ZIP and MSI packaging. Internal RemoteBuddy assembly names are retained for WPF resource compatibility.
- On 2026-12-27, replaced inherited UI artwork with locally generated schematics, limited optional VB-CABLE retrieval to vendor hosts and removed the disabled system-file attachment code. The device probe opens a blank issue template without sending notes or identifiers in the URL.

## Source distribution

This repository publishes source only. Read [DISTRIBUTION.md](DISTRIBUTION.md) before packaging for others. Include the matching editable source, guide generator, dependencies and build scripts with any binary release. See [LICENSE](LICENSE), [BUILD.md](BUILD.md) and [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md). Before redistribution verify the exact dependency versions, license texts, build and source availability. VB-CABLE, Codex, speech applications and fonts are not bundled.
