// RemoteMate modification, 2026-12-26. SPDX-License-Identifier: GPL-3.0-only
using RemoteBuddy.Core.Models;
using RemoteBuddy.Core.Localization;

namespace RemoteBuddy.App.Services;

internal interface IPointerSink
{
    void Move(int dx, int dy);
    bool Left(bool down);
    void Right();
    void Notify(string message);
}

// Events here come directly from the selected remote. No PC keyboard listener is involved.
internal sealed class RemoteMotion(IPointerSink output)
{
    internal bool Mouse { get; private set; } = true;
    internal bool DragLock { get; set; }
    internal double Speed { get; set; } = 1;
    internal bool Active => direction != RemoteButton.None || pressed || left || latched;
    private RemoteButton direction;
    private ulong owner;
    private long start, frame, pressTime, limit;
    private bool pressed, left, latched, moved;
    private double fraction;

    private void Travel(int distance)
    {
        if (distance <= 0 || direction == RemoteButton.None) return;
        if (left) moved = true;
        var (x, y) = direction switch
        {
            RemoteButton.Up => (0, -distance), RemoteButton.Down => (0, distance),
            RemoteButton.Left => (-distance, 0), RemoteButton.Right => (distance, 0),
            _ => (0, 0)
        };
        output.Move(x, y);
    }

    private void Drop()
    {
        if (left && output.Left(false)) left = false;
        pressed = latched = false;
    }

    internal void Clear(ulong? address = null)
    {
        if (address.HasValue && address != owner) return;
        direction = RemoteButton.None;
        Drop();
    }

    internal void Switch()
    {
        Clear();
        Mouse = !Mouse;
        output.Notify(AppLocalization.Get(Mouse ? "Community_Mouse" : "Community_Keyboard"));
    }

    internal bool Special(RemoteButton button, ConfiguredButtonAction action)
    {
        if (action.Action != ButtonAction.CustomShortcut) return false;
        if (button == RemoteButton.Input && action.Shortcut == "F24") { Switch(); return true; }
        if (button == RemoteButton.Home && action.Shortcut == "F23")
        {
            if (left) Drop(); else output.Right();
            return true;
        }
        return false;
    }

    internal bool Down(ulong address, RemoteButton button, byte usage, long now)
    {
        if (usage != ButtonActionCatalog.GetDirectPassthroughKeyUsage(button)) return false;
        if (button != RemoteButton.Ok && (!Mouse || !ButtonActionCatalog.IsDirectional(button))) return false;
        if (owner != address) { Clear(); owner = address; }
        if (button == RemoteButton.Ok)
        {
            if (pressed) return true;
            if (latched) { Drop(); output.Notify(AppLocalization.Get("Community_Dropped")); return true; }
            moved = false;
            pressTime = now;
            left = pressed = output.Left(true);
        }
        else if (direction != button)
        {
            direction = button;
            start = frame = now;
            fraction = 0;
            Travel(5);
        }
        return true;
    }

    internal bool Up(ulong address, RemoteButton button, long now)
    {
        if (owner != address) return false;
        if (direction != RemoteButton.None && direction == button) { direction = RemoteButton.None; return true; }
        if (button != RemoteButton.Ok || !pressed) return false;
        pressed = false;
        if (left && Mouse && DragLock && !moved && now - pressTime >= 650)
        {
            latched = true;
            limit = now + 12000;
            output.Notify(AppLocalization.Get("Community_Dragging"));
        }
        else Drop();
        return true;
    }

    internal void Tick(long now)
    {
        if (latched && now >= limit) { Drop(); output.Notify(AppLocalization.Get("Community_Released")); }
        if ((pressed && now - pressTime >= 15000) || (left && !latched && !pressed)) Drop();
        if (direction == RemoteButton.None) return;
        long elapsed = now - start;
        if (elapsed >= 20000) { direction = RemoteButton.None; return; }
        long dt = Math.Clamp(now - frame, 0, 34);
        frame = now;
        if (elapsed < 165) return;
        double u = Math.Min(1, (elapsed - 165) / 1100.0);
        fraction += (125 + 1475 * u * u * (3 - 2 * u)) * Speed * dt / 1000;
        int step = (int)fraction;
        fraction -= step;
        Travel(step);
    }
}
