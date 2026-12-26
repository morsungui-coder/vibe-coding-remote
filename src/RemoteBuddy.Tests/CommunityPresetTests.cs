// RemoteMate Community, 2026-12-26. SPDX-License-Identifier: GPL-3.0-only
using RemoteBuddy.App.Services;
using RemoteBuddy.Core.Config;
using RemoteBuddy.Core.InputTools;
using RemoteBuddy.Core.Models;
using RemoteBuddy.Core.Localization;
using Xunit;

namespace RemoteBuddy.Tests;

public class CommunityPresetTests
{
    private static Dictionary<RemoteButton, ButtonMapping> Keys() =>
        RemoteDevice.CreateDefaultMappings(RemoteModelType.GoogleG9N9N).ToDictionary(x => x.Button);

    [Fact] public void FreshProfileIsPrivateAndReconnectingPreservesEdits()
    {
        var path = Path.Combine(Path.GetTempPath(), $"community-profile-{Guid.NewGuid():N}.json");
        try
        {
            Assert.False(ConfigService.ReadDiagnosticLoggingEnabled(path));
            var service = new ConfigService(path);
            Assert.True(service.Current.NeedsInitialOnboarding);
            Assert.Empty(service.Current.Devices);
            Assert.False(service.Current.DiagnosticLoggingEnabled);
            Assert.False(service.Current.LaunchAtStartup);
            Assert.False(service.Current.ReceiveUpdateNotifications);
            Assert.Equal(TargetInputTool.Custom,service.Current.InputTool.Tool);
            Assert.Equal(VoiceTriggerMode.HoldToTalk,service.Current.InputTool.TriggerMode);
            Assert.Equal("Ctrl+F8",service.Current.InputTool.Shortcut);
            RemoteDevice NewRemote() => new() { BluetoothAddress=1234, Name="Test remote", ModelType=RemoteModelType.GoogleG9N9N };
            var remote=service.UpsertDevice(NewRemote());
            Assert.Equal(G9N9NVoiceButtonMode.HoldToTalk,remote.VoiceButtonMode);
            Assert.Equal(14,remote.Mappings.Count);
            remote.VoiceButtonMode=G9N9NVoiceButtonMode.SmartToggle;
            remote.Mappings.Single(x=>x.Button==RemoteButton.Input).SingleClick!.Shortcut="F9";
            service.Current.InputTool.Shortcut="Ctrl+F10";
            Assert.True(service.Save());
            var opened=new ConfigService(path);
            var saved=opened.UpsertDevice(NewRemote());
            Assert.Single(opened.Current.Devices);
            Assert.Equal("Ctrl+F10",opened.Current.InputTool.Shortcut);
            Assert.Equal(G9N9NVoiceButtonMode.SmartToggle,saved.VoiceButtonMode);
            Assert.Equal("F9",saved.Mappings.Single(x=>x.Button==RemoteButton.Input).SingleClick!.Shortcut);
        }
        finally { File.Delete(path); File.Delete(path+".bak"); }
    }

    [Theory]
    [InlineData(RemoteButton.Left,80)]
    [InlineData(RemoteButton.Right,79)]
    [InlineData(RemoteButton.Up,82)]
    [InlineData(RemoteButton.Down,81)]
    [InlineData(RemoteButton.Ok,44)]
    public void DirectionAndOkUsePointerPath(RemoteButton key, int usage)
    {
        var press=Keys()[key].SingleClick!;
        Assert.Equal(ButtonAction.DirectPassthrough,press.Action);
        Assert.Equal(usage,(int)press.PassthroughUsage);
    }

    [Fact] public void AllShortAndLongActionsMatchTheGuide()
    {
        var map=Keys();
        Assert.Equal(14,map.Count);
        void Check(RemoteButton button,ButtonAction tap,ButtonAction hold)
        {
            Assert.Equal(tap,map[button].GetEffectiveAction(ButtonTrigger.SingleClick).Action);
            Assert.Equal(hold,map[button].GetEffectiveAction(ButtonTrigger.LongPress).Action);
        }
        Check(RemoteButton.Power,ButtonAction.DeleteBackward,ButtonAction.RepeatSingleClick);
        Check(RemoteButton.VolumeUp,ButtonAction.VolumeUp,ButtonAction.RepeatSingleClick);
        Check(RemoteButton.VolumeDown,ButtonAction.VolumeDown,ButtonAction.RepeatSingleClick);
        Check(RemoteButton.YouTube,ButtonAction.ScrollUp,ButtonAction.RepeatSingleClick);
        Check(RemoteButton.Netflix,ButtonAction.ScrollDown,ButtonAction.RepeatSingleClick);
        Check(RemoteButton.Home,ButtonAction.CustomShortcut,ButtonAction.Escape);
        Check(RemoteButton.Back,ButtonAction.ReturnKey,ButtonAction.ShiftReturn);
        Check(RemoteButton.Mute,ButtonAction.Tab,ButtonAction.CustomShortcut);
        Check(RemoteButton.Input,ButtonAction.CustomShortcut,ButtonAction.AppSwitcher);
        Assert.Equal("Shift+Tab",map[RemoteButton.Mute].LongPress!.Shortcut);
        Assert.Equal("F23",map[RemoteButton.Home].SingleClick!.Shortcut);
        Assert.True(QuickGuide.Supports(RemoteModelType.GoogleG9N9N,map[RemoteButton.Input]));
    }

    [Fact] public void StartupDoesNotTargetUpstreamOrPersonalVersion()
    {
        Assert.Equal("RemoteMateCommunity",CommunityStartup.ValueName);
        Assert.Equal("\"X:\\Program Files\\Preview\\RemoteMate.Community.exe\" --minimized",
            CommunityStartup.Command(@"X:\Program Files\Preview\RemoteMate.Community.exe"));
        Assert.Equal("鼠标模式",AppLocalization.GetForLanguage("zh-CN","Community_Mouse"));
        Assert.Equal("Mouse mode",AppLocalization.GetForLanguage("en-US","Community_Mouse"));
    }
}
