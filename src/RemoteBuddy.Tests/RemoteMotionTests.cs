// RemoteMate 2026-12-26, SPDX-License-Identifier: GPL-3.0-only
using RemoteBuddy.App.Services;
using RemoteBuddy.Core.Models;
using Xunit;

namespace RemoteBuddy.Tests;

public class RemoteMotionTests
{
    private sealed class Output : IPointerSink
    {
        public int X, Y, RightClicks, LeftDown, LeftUp;
        public void Move(int x,int y) { X+=x; Y+=y; }
        public bool Left(bool down) { if(down)LeftDown++; else LeftUp++; return true; }
        public void Right()=>RightClicks++;
        public void Notify(string message){}
    }
    private static ConfiguredButtonAction Key(string value)=>new(){Action=ButtonAction.CustomShortcut,Shortcut=value};

    [Theory]
    [InlineData(RemoteButton.Left,80,-5,0)]
    [InlineData(RemoteButton.Right,79,5,0)]
    [InlineData(RemoteButton.Up,82,0,-5)]
    [InlineData(RemoteButton.Down,81,0,5)]
    public void TapHoldReleaseAndKeyboard(RemoteButton b,int usage,int dx,int dy)
    {
        Output o=new();RemoteMotion m=new(o);
        Assert.True(m.Mouse);
        Assert.True(m.Down(10,b,(byte)usage,0));
        m.Tick(130);
        Assert.Equal((dx,dy),(o.X,o.Y));
        for(int t=140;t<2000;t+=12)m.Tick(t);
        Assert.True(System.Math.Abs(o.X+o.Y)>1400);
        Assert.True(m.Up(10,b,2001));
        var last=(o.X,o.Y);m.Tick(2200);Assert.Equal(last,(o.X,o.Y));
        Assert.True(m.Special(RemoteButton.Input,Key("F24")));
        Assert.False(m.Mouse);
        Assert.False(m.Down(10,b,(byte)usage,2300));
        Assert.False(m.Up(10,b,2400));
        Assert.True(m.Special(RemoteButton.Input,Key("F24")));
        Assert.True(m.Mouse);
    }

    [Fact] public void BothModesKeepClicksAndRespectOverrides()
    {
        Output o=new();RemoteMotion m=new(o);
        foreach(var i in new[]{1,2}){
            Assert.True(m.Down(10,RemoteButton.Ok,44,0));
            m.Down(10,RemoteButton.Ok,44,10);
            Assert.True(m.Up(10,RemoteButton.Ok,20));
            Assert.True(m.Special(RemoteButton.Home,Key("F23")));
            Assert.Equal((i,i,i),(o.LeftDown,o.LeftUp,o.RightClicks));
            Assert.False(m.Special(RemoteButton.Home,Key("Escape")));
            Assert.False(m.Special(RemoteButton.Input,Key("F23")));
            Assert.False(m.Down(10,RemoteButton.Ok,40,100));
            Assert.False(m.Down(10,RemoteButton.Up,40,100));
            m.Switch();
        }
    }
    [Fact] public void DisconnectAndSwitchAlwaysRelease()
    {
        Output o=new();RemoteMotion m=new(o);
        m.Down(10,RemoteButton.Ok,44,0);m.Down(10,RemoteButton.Up,82,15);
        m.Clear(9);Assert.True(m.Active);
        m.Clear(10);Assert.False(m.Active);Assert.Equal(1,o.LeftUp);
        m.Down(10,RemoteButton.Ok,44,40);m.Switch();
        Assert.False(m.Active);Assert.Equal(2,o.LeftUp);
    }
    [Fact] public void DragLockIsOptionalAndTimesOut()
    {
        Output o=new();RemoteMotion m=new(o);
        m.Down(10,RemoteButton.Ok,44,0);m.Up(10,RemoteButton.Ok,700);
        Assert.False(m.Active);
        m.DragLock=true;
        m.Down(10,RemoteButton.Ok,44,1000);m.Up(10,RemoteButton.Ok,1700);
        Assert.True(m.Active);m.Tick(13701);Assert.False(m.Active);Assert.Equal(2,o.LeftUp);
        m.Down(10,RemoteButton.Ok,44,15000);m.Tick(30001);
        Assert.False(m.Active);Assert.Equal(3,o.LeftUp);
    }
}
