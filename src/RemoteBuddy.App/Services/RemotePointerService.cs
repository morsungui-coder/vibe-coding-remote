// RemoteMate modification, 2026-12-26. SPDX-License-Identifier: GPL-3.0-only
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Win32;
using RemoteBuddy.Core.Diagnostics;
using RemoteBuddy.Core.Localization;
using RemoteBuddy.Core.Models;

namespace RemoteBuddy.App.Services;

internal sealed class RemotePointerService : IPointerSink, IDisposable, INotifyPropertyChanged
{
    internal static RemotePointerService? Current { get; private set; }
    internal static void Start() => Current ??= new RemotePointerService();
    private static string Prefs => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"RemoteMateCommunity","pointer.json");
    private sealed record Preferences(double Speed, bool DragLock);
    private readonly DispatcherTimer motionTimer = new(DispatcherPriority.Input) { Interval=TimeSpan.FromMilliseconds(12) };
    private readonly DispatcherTimer hideTimer = new() { Interval=TimeSpan.FromMilliseconds(1500) };
    private readonly DispatcherTimer saveTimer = new() { Interval=TimeSpan.FromMilliseconds(450) };
    private readonly RemoteMotion state;
    private Window? toast;
    private readonly Dispatcher ui = Dispatcher.CurrentDispatcher;
    public event PropertyChangedEventHandler? PropertyChanged;
    public string Mode => AppLocalization.Get(state.Mouse ? "Community_Mouse" : "Community_Keyboard");
    public string ChangeMode => AppLocalization.Get(state.Mouse ? "Community_ToKeyboard" : "Community_ToMouse");
    public double Speed {
        get => state.Speed;
        set { state.Speed=Math.Clamp(value,0.4,2.0); Changed(); }
    }
    public bool DragLock {
        get => state.DragLock;
        set { state.Clear(); state.DragLock=value; Changed(); }
    }
    private void Changed()
    {
        PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(null));
        saveTimer.Stop(); saveTimer.Start();
    }
    private void Save()
    {
        saveTimer.Stop();
        try {
            Directory.CreateDirectory(Path.GetDirectoryName(Prefs)!);
            File.WriteAllText(Prefs+".tmp",JsonSerializer.Serialize(new Preferences(Speed,DragLock)));
            File.Move(Prefs+".tmp",Prefs,true);
        } catch (Exception ex) { AppLogger.Warn("Pointer settings: "+ex.Message,"RemoteMate"); }
    }
    private RemotePointerService()
    {
        state = new RemoteMotion(this);
        try {
            if (File.Exists(Prefs) && JsonSerializer.Deserialize<Preferences>(File.ReadAllText(Prefs)) is {} p) {
                state.DragLock=p.DragLock; state.Speed=Math.Clamp(p.Speed,0.4,2.0);
            }
        } catch (Exception ex) { AppLogger.Warn("Pointer settings: "+ex.Message,"RemoteMate"); }
        motionTimer.Tick+=(_,_)=>{state.Tick(Environment.TickCount64); if(!state.Active)motionTimer.Stop();};
        hideTimer.Tick+=(_,_)=>{hideTimer.Stop();toast?.Hide();};
        saveTimer.Tick+=(_,_)=>Save();
        SystemEvents.SessionSwitch+=SessionChanged;
        SystemEvents.PowerModeChanged+=PowerChanged;
        AppLogger.Info("RemoteMate pointer ready, default=mouse","RemoteMate");
    }
    private void SessionChanged(object sender, SessionSwitchEventArgs e) => ui.BeginInvoke(()=>Clear());
    private void PowerChanged(object sender, PowerModeChangedEventArgs e) => ui.BeginInvoke(()=>Clear());
    public void Toggle(){state.Switch();}
    public void Clear(ulong? address=null) {state.Clear(address);}
    internal bool Press(ulong address, RemoteButton key, byte usage)
    {
        if(!state.Down(address,key,usage,Environment.TickCount64))return false;
        if(state.Active&&!motionTimer.IsEnabled)motionTimer.Start();
        AppLogger.Info($"Pointer down: {key} mode={Mode}","RemoteMate");return true;
    }
    internal bool Release(ulong address,RemoteButton key) {
        bool used=state.Up(address,key,Environment.TickCount64);
        if(used)AppLogger.Info($"Pointer up: {key}","RemoteMate");
        return used;
    }
    internal bool Special(RemoteButton key,ConfiguredButtonAction action)
    {
        if(!state.Special(key,action))return false;
        AppLogger.Info($"Pointer action: {key} mode={Mode}","RemoteMate");return true;
    }
    [StructLayout(LayoutKind.Sequential)] private struct Position { public int X,Y; }
    [DllImport("user32.dll")] private static extern bool GetCursorPos(out Position p);
    [DllImport("user32.dll")] private static extern bool SetCursorPos(int x,int y);
    [StructLayout(LayoutKind.Sequential)] private struct Input {public uint type; public MouseEvent mouse;}
    [StructLayout(LayoutKind.Sequential)] private struct MouseEvent {public int x,y,data,flags,time;public nint extra;}
    [DllImport("user32.dll")] private static extern uint SendInput(uint n,Input[] events,int size);
    private static bool Send(params int[] flags)
    {
        var batch=flags.Select(f=>new Input {mouse=new MouseEvent {flags=f}}).ToArray();
        return SendInput((uint)batch.Length,batch,Marshal.SizeOf<Input>())==batch.Length;
    }
    public void Move(int x,int y){if(GetCursorPos(out var p))SetCursorPos(p.X+x,p.Y+y);}
    public bool Left(bool down)=>Send(down?2:4);
    public void Right(){if(!Send(8,16))Send(16);}
    public void Notify(string message)
    {
        PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(null));
        toast??=new Window{WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,ShowActivated=false,
            Focusable=false,ShowInTaskbar=false,Topmost=true,AllowsTransparency=true,IsHitTestVisible=false,
            Background=Brushes.Transparent,SizeToContent=SizeToContent.WidthAndHeight};
        toast.Content=new Border{Padding=new Thickness(22,10,22,10),CornerRadius=new CornerRadius(12),
            Background=new SolidColorBrush(Color.FromRgb(23,32,47)),Child=new TextBlock{Text="●   "+message,
            Foreground=new SolidColorBrush(Color.FromRgb(118,234,213)),FontSize=16,FontWeight=FontWeights.SemiBold}};
        var area=SystemParameters.WorkArea;
        toast.Top=area.Top+42;
        toast.Left=area.Left+(area.Width-160)/2;
        if(!toast.IsVisible)toast.Show();
        toast.UpdateLayout(); toast.Left=area.Left+(area.Width-toast.ActualWidth)/2;
        hideTimer.Stop();hideTimer.Start();
    }
    public void Dispose()
    {
        SystemEvents.SessionSwitch-=SessionChanged;
        SystemEvents.PowerModeChanged-=PowerChanged;
        if(saveTimer.IsEnabled)Save();
        motionTimer.Stop();hideTimer.Stop();state.Clear();toast?.Close();Current=null;
    }
}
