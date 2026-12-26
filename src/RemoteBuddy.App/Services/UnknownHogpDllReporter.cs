// Copyright (C) 2026 Remote Buddy Contributors
// SPDX-License-Identifier: GPL-3.0-only

using System.Diagnostics;
using System.IO;
using System.Reflection;
using Microsoft.Win32;
using RemoteBuddy.Platform.Windows.Input;

namespace RemoteBuddy.App.Services;

public sealed record UnknownHogpDllInfo(
    string ModulePath,
    string Sha256,
    string FileVersion,
    string ProductVersion,
    string WindowsBuild,
    string AppVersion);

/// <summary>Inspect local version information only. Do not copy or attach system files.</summary>
public static class UnknownHogpDllReporter
{

    public static UnknownHogpDllInfo? Inspect(string? modulePath = null)
    {
        string path = string.IsNullOrWhiteSpace(modulePath)
            ? HidOverGattLayouts.DefaultModulePath
            : modulePath;
        if (!OperatingSystem.IsWindows() || !File.Exists(path))
            return null;

        try
        {
            if (HidOverGattLayouts.TryResolveFromFile(path, out _, out string sha256) ||
                string.IsNullOrWhiteSpace(sha256) || sha256.Length < 12)
                return null;

            var version = FileVersionInfo.GetVersionInfo(path);
            string appVersion = Assembly.GetEntryAssembly()?.GetName().Version?.ToString() ?? "unknown";
            return new UnknownHogpDllInfo(
                path,
                sha256,
                string.IsNullOrWhiteSpace(version.FileVersion) ? "unknown" : version.FileVersion,
                string.IsNullOrWhiteSpace(version.ProductVersion) ? "unknown" : version.ProductVersion,
                ReadWindowsBuild(),
                appVersion);
        }
        catch
        {
            return null;
        }
    }

    private static string ReadWindowsBuild()
    {
        try
        {
            using var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion");
            string? build = key?.GetValue("CurrentBuild")?.ToString();
            string? ubr = key?.GetValue("UBR")?.ToString();
            if (!string.IsNullOrWhiteSpace(build))
                return string.IsNullOrWhiteSpace(ubr) ? build : $"{build}.{ubr}";
        }
        catch { }
        return Environment.OSVersion.Version.ToString();
    }
}
