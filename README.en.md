![Vibe Coding Tools · Vibe Remote](guide/cover.png)

# Vibe Remote · Vibe Coding voice remote

[简体中文](README.md) · [Source release](https://github.com/morsungui-coder/vibe-coding-remote/releases/tag/v0.1.0-preview.2) · [Build on Windows](BUILD.md) · GPL-3.0-only

**Pick up the remote. Put down the keyboard.** Hold the voice button to dictate a prompt, move the pointer with the D-pad and press Back to send Enter. Vibe Remote pairs a Chromecast remote with Windows so you can control an AI coding session away from your desk. Your dictation app handles transcription.

**Vibe Coding Tools** · [Vibe Ledger](https://github.com/morsungui-coder/vibe-coding-ledger/blob/main/README.en.md) — Track tokens, cache hits and estimated Codex costs.

**Source preview only.** Follow the [Windows build instructions](BUILD.md) to generate local packages. GitHub’s Download ZIP contains source files. The MSI and ZIP below are local build outputs. Read the [distribution review](DISTRIBUTION.md) and [permission notes](PRIVACY.md) before use.

![Remote button guide for the G9N9N preset](guide/RemoteMateGuide.en.png)

Previously RemoteMate Community. The executable remains `RemoteMate.Community.exe` to preserve compatibility.

## Getting started

1. Use a Windows x64 PC with Bluetooth LE and a **Chromecast Voice Remote G9N9N**. A matching Bluetooth name alone does not establish compatibility. Other remotes retain upstream behavior where supported.
2. Quit other editions from the tray. Install the MSI or extract the entire ZIP to a separate folder. The MSI adds a Start menu shortcut and installs under Program Files. It does not install drivers, start the app or register a login task. Preview builds are unsigned. Verify the source and published checksums before use.
3. In Windows Bluetooth settings, start adding a device. Hold Back and Home until the remote flashes, then select Chromecast Remote. Skip pairing if already paired.
4. Launch **RemoteMate.Community.exe**. Use the first-run wizard to select a device, voice application and shortcut. Pointer controls do not require a speech application.
5. Use the direction pad to move, OK to click and Home to right-click. Hold Home for Esc. Tap Input to switch between pointer and arrow keys. Double-tap Input for the guide, then tap once to dismiss it. A single tap waits about 300 ms for a possible second tap. Each launch starts in mouse mode.

## Speech

Install [VB-CABLE](https://vb-audio.com/Cable/) separately if needed. Choose **CABLE Output** as the microphone in the application receiving speech. Leave your usual speakers or headphones selected for playback. The initial custom shortcut is **Ctrl + F8** in hold-to-talk mode. Configure the same global shortcut in the receiving app, such as Codex, or select a different tool and shortcut in the wizard.

Focus a blank editor, hold the voice button, speak and release. Review the text before pressing Back, which sends Enter. Some applications submit the message immediately.

## Troubleshooting

- **Mute sends both Tab and mute, or Home opens a browser.** Quit other editions and check device capture under Permissions and Drivers. Standard permissions may not provide exclusive input. After changing editions, save work and restart Windows if needed.
- **Audio level moves but no text appears.** Check microphone selection, shortcut, trigger mode, focus and the speech application's availability.
- **Guide does not open.** The G9N9N preset uses direct passthrough for direction keys and OK, F23 for Home and F24 for Input. Assigning a custom double-tap takes precedence. The tray menu also opens the guide. The image shows the preset and does not follow later remaps.

The upstream device capture feature can require administrator privileges and uses Frida Gadget with the Windows device host. Some speech presets need an additional virtual keyboard driver. Read [Privacy and permissions](PRIVACY.md) before use. Never disable security protections to run this preview.

Settings live in `%APPDATA%\RemoteMateCommunity`. Diagnostic logging and current-user login startup are off by default. The optional sign-in setting does not request elevation or launch third-party apps. Turn it off and exit from the tray before uninstalling the MSI through Windows Settings or removing the extracted ZIP folder. The profile and separately installed devices remain.

## Development

This independent fork of [Remote Buddy Windows](https://github.com/zfdang/remote-buddy-windows) is a source preview. Clean installation, removal and physical Bluetooth voice tests on a separate PC are pending. See [Build and test](BUILD.md), [modifications and origin](NOTICE.md), [third-party notices](THIRD_PARTY_NOTICES.md) and [license](LICENSE).
