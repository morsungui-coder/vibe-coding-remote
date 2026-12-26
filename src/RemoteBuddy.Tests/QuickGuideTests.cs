// RemoteMate local integration. SPDX-License-Identifier: GPL-3.0-only
using RemoteBuddy.Core.Models;
using RemoteBuddy.App.Services;
using Xunit;

namespace RemoteBuddy.Tests;

public class QuickGuideTests
{
    private readonly List<ButtonAction> actions = new();
    private readonly RemoteButtonGestures gestures;
    private readonly ButtonMapping mapping = new() {
        Button = RemoteButton.Input,
        SingleClick = new() { Action = ButtonAction.CustomShortcut, Shortcut = "F24" },
        LongPress = new() { Action = ButtonAction.AppSwitcher },
    };
    private int shown;
    private Action? pending;
    private int delay;
    private bool focused = true;
    public QuickGuideTests()
    {
        gestures = new RemoteButtonGestures((ms, fire) => {
            pending = fire; delay = ms;
            return () => { if (pending == fire) pending = null; };
        }, a => actions.Add(a.Action));
    }
    private void Down() => gestures.HandleDown(mapping, () => focused, doubleClickFallback: () => shown++);
    private void Up() => gestures.HandleUp(RemoteButton.Input);
    private void Tap() { Down(); Up(); }
    private void Elapse(int ms)
    {
        Assert.Equal(ms,delay); var fire=pending; pending=null; Assert.NotNull(fire); fire();
    }
    [Fact] public void SingleSwitchesAfterDoubleClickWindow()
    {
        Assert.True(QuickGuide.Supports(RemoteModelType.GoogleG9N9N,mapping));
        Tap(); Assert.Empty(actions); Elapse(300);
        Assert.Equal(ButtonAction.CustomShortcut,Assert.Single(actions)); Assert.Equal(0,shown);
    }
    [Fact] public void DoubleDoesNotSwitchOrExecuteLongPress()
    {
        Tap(); var delayed = pending; Tap(); delayed!();
        Assert.Equal(1,shown); Assert.Empty(actions); Assert.Null(pending);
        Assert.Null(mapping.DoubleClick);
    }
    [Fact] public void HoldStillSwitchesApplications()
    {
        Down(); Elapse(550); Up();
        Assert.Equal(ButtonAction.AppSwitcher,Assert.Single(actions)); Assert.Equal(0,shown); Assert.Null(pending);
    }
    [Fact] public void ResetClearsPendingClick()
    {
        Tap(); var delayed = pending; gestures.Reset(); delayed!();
        Assert.Null(pending); Assert.Equal(0,shown); Assert.Empty(actions);
    }
    [Fact] public void ForegroundChangeCancelsFallback()
    {
        Tap(); Down(); focused=false; Up(); Assert.Equal(0,shown); Assert.Empty(actions);
    }
    [Fact] public void ExplicitUserDoubleClickRespected()
    {
        mapping.DoubleClick = new() { Action = ButtonAction.Escape };
        Assert.False(QuickGuide.Supports(RemoteModelType.GoogleG9N9N,mapping));
        Tap(); Tap(); Assert.Equal(ButtonAction.Escape,Assert.Single(actions)); Assert.Equal(0,shown);
    }
    [Fact] public void OtherKeysModelsAndShortcutsAreUnaffected()
    {
        Assert.False(QuickGuide.Supports(RemoteModelType.GoogleGY3LE,mapping));
        mapping.Button=RemoteButton.Home;
        Assert.False(QuickGuide.Supports(RemoteModelType.GoogleG9N9N,mapping));
        mapping.Button=RemoteButton.Input; mapping.SingleClick!.Shortcut="F8";
        Assert.False(QuickGuide.Supports(RemoteModelType.GoogleG9N9N,mapping));
    }
}
