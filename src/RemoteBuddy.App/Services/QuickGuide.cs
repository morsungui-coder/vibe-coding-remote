// RemoteMate local integration. SPDX-License-Identifier: GPL-3.0-only
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using RemoteBuddy.Core.Models;
using RemoteBuddy.Core.Diagnostics;
using RemoteBuddy.Core.Localization;

namespace RemoteBuddy.App.Services;

internal static class QuickGuide
{
    private static Window? view;
    internal static bool Visible => view?.IsVisible == true;

    internal static bool Supports(RemoteModelType model, ButtonMapping mapping) =>
        model == RemoteModelType.GoogleG9N9N && mapping.Button == RemoteButton.Input &&
        mapping.GetEffectiveAction(ButtonTrigger.SingleClick) is { Action: ButtonAction.CustomShortcut, Shortcut: "F24" } &&
        mapping.GetEffectiveAction(ButtonTrigger.DoubleClick).Action == ButtonAction.Disabled;

    internal static bool DismissOnInput(RemoteModelType model, RemoteButton button)
    {
        if (model != RemoteModelType.GoogleG9N9N || button != RemoteButton.Input || !Visible)
            return false;
        Dismiss();
        return true;
    }

    internal static void Dismiss()
    {
        view?.Close();
    }

    internal static BitmapImage LoadImage(int pixelWidth)
    {
        var bitmap = new BitmapImage();
        bitmap.BeginInit();
        bitmap.CacheOption = BitmapCacheOption.OnLoad;
        bitmap.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
        bitmap.DecodePixelWidth = Math.Clamp(pixelWidth, 640, 3840);
        string asset = AppLocalization.IsChinese ? "RemoteMateGuide.png" : "RemoteMateGuide.en.png";
        bitmap.UriSource = new Uri("pack://application:,,,/RemoteBuddy.App;component/Resources/" + asset);
        bitmap.EndInit();
        bitmap.Freeze();
        return bitmap;
    }

    internal static void Show()
    {
        if (Visible) return;
        try
        {
            Rect area = SystemParameters.WorkArea;
            double w = Math.Floor(Math.Min(area.Width, area.Height * 1.6) * 0.95);
            double h = Math.Round(w / 1.6);
            var picture = new Image {
                Source = LoadImage((int)Math.Ceiling(w * 2)),
                Stretch = Stretch.Uniform, Cursor = Cursors.Hand
            };
            RenderOptions.SetBitmapScalingMode(picture, BitmapScalingMode.HighQuality);
            var window = new Window {
                Title = AppLocalization.Get("Community_OpenGuide"),
                WindowStyle = WindowStyle.None, ResizeMode = ResizeMode.NoResize,
                ShowInTaskbar = false, ShowActivated = false, Focusable = false,
                Topmost = true, UseLayoutRounding = true,
                WindowStartupLocation = WindowStartupLocation.Manual,
                Left = area.Left + (area.Width - w) / 2, Top = area.Top + (area.Height - h) / 2,
                Width = w, Height = h, Content = picture
            };
            window.Closed += (_, _) => {
                if (ReferenceEquals(view, window)) view = null;
                AppLogger.Info("Quick guide closed", "RemoteMate");
            };
            window.MouseLeftButtonUp += (_, e) => { e.Handled = true; Dismiss(); };
            window.PreviewKeyDown += (_, e) => { if (e.Key == Key.Escape) { e.Handled = true; Dismiss(); } };
            view = window;
            window.Show();
            AppLogger.Info("Quick guide shown", "RemoteMate");
        }
        catch (Exception e)
        {
            view = null;
            AppLogger.Warn("Cannot display quick guide: " + e.Message, "RemoteMate");
        }
    }
}
