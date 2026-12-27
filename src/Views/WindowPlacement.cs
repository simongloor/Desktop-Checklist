using System.Runtime.InteropServices;
using System.Windows;

namespace DesktopChecklist.Views;

/// <summary>Makes sure windows open where they can be seen and grabbed.</summary>
public static class WindowPlacement
{
    private const uint MONITOR_DEFAULTTONULL = 0;
    private const uint MONITOR_DEFAULTTONEAREST = 2;

    // The point that must be on a screen, measured from the top of the window.
    private const double HandleOffset = 8;

    /// <summary>
    /// Positions the window. If that spot is not on any screen, e.g. after a
    /// monitor was removed, the window goes to the nearest screen instead.
    /// </summary>
    public static void Place(Window window, double left, double top, double width, double height)
    {
        if (!IsOnScreen(left, top, width))
        {
            var area = NearestWorkArea(left, top, width);
            left = Math.Clamp(left, area.Left, Math.Max(area.Left, area.Right - width));
            top = Math.Clamp(top, area.Top, Math.Max(area.Top, area.Bottom - height));
        }

        window.Left = left;
        window.Top = top;
    }

    public static bool IsOnScreen(double left, double top, double width) =>
        MonitorFromPoint(HandlePoint(left, top, width), MONITOR_DEFAULTTONULL) != IntPtr.Zero;

    private static Rect NearestWorkArea(double left, double top, double width)
    {
        var monitor = MonitorFromPoint(HandlePoint(left, top, width), MONITOR_DEFAULTTONEAREST);
        var info = new MonitorInfo { Size = Marshal.SizeOf<MonitorInfo>() };
        if (!GetMonitorInfo(monitor, ref info))
            return SystemParameters.WorkArea;

        var area = info.WorkArea;
        return new Rect(
            new Point(area.Left / Scale, area.Top / Scale),
            new Point(area.Right / Scale, area.Bottom / Scale));
    }

    /// <summary>Screen pixels per WPF unit.</summary>
    private static double Scale => GetDpiForSystem() / 96.0;

    private static NativePoint HandlePoint(double left, double top, double width) => new()
    {
        X = (int)((left + width / 2) * Scale),
        Y = (int)((top + HandleOffset) * Scale),
    };

    [StructLayout(LayoutKind.Sequential)]
    private struct NativePoint
    {
        public int X;
        public int Y;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct NativeRect
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MonitorInfo
    {
        public int Size;
        public NativeRect Monitor;
        public NativeRect WorkArea;
        public uint Flags;
    }

    [DllImport("user32.dll")]
    private static extern IntPtr MonitorFromPoint(NativePoint point, uint flags);

    [DllImport("user32.dll", EntryPoint = "GetMonitorInfoW")]
    private static extern bool GetMonitorInfo(IntPtr monitor, ref MonitorInfo info);

    [DllImport("user32.dll")]
    private static extern uint GetDpiForSystem();
}
