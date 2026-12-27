using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace DesktopChecklist.Services;

/// <summary>Keeps windows on the desktop, behind all other windows.</summary>
public static class DesktopLayer
{
    private const int WM_WINDOWPOSCHANGING = 0x0046;
    private const int GWL_EXSTYLE = -20;
    private const int WS_EX_TOOLWINDOW = 0x00000080;
    private const uint SWP_NOSIZE = 0x0001;
    private const uint SWP_NOMOVE = 0x0002;
    private const uint SWP_NOZORDER = 0x0004;
    private const uint SWP_NOACTIVATE = 0x0010;
    private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
    private const int DWMWCP_ROUND = 2;
    private static readonly IntPtr HWND_BOTTOM = new(1);

    private static readonly int TaskbarCreated = RegisterWindowMessage("TaskbarCreated");

    /// <summary>Call this before the window is shown.</summary>
    public static void Attach(Window window)
    {
        // Owned by the desktop, the window stays visible when "Show desktop" (Win+D) is used.
        var helper = new WindowInteropHelper(window) { Owner = FindWindow("Progman", null) };

        window.SourceInitialized += (_, _) =>
        {
            var handle = helper.Handle;

            // Tool windows are left out of Alt+Tab.
            SetWindowLong(handle, GWL_EXSTYLE, GetWindowLong(handle, GWL_EXSTYLE) | WS_EX_TOOLWINDOW);

            var corners = DWMWCP_ROUND;
            DwmSetWindowAttribute(handle, DWMWA_WINDOW_CORNER_PREFERENCE, ref corners, sizeof(int));

            HwndSource.FromHwnd(handle)!.AddHook(StayAtBottom);
            SetWindowPos(handle, HWND_BOTTOM, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE);
        };
    }

    /// <summary>
    /// Runs the action when Explorer has restarted. That destroys the desktop
    /// and every window attached to it. Dispose the result to stop listening.
    /// </summary>
    public static IDisposable OnDesktopRecreated(Action action)
    {
        var listener = new HwndSource(new HwndSourceParameters("DesktopChecklistListener")
        {
            WindowStyle = 0,
            Width = 0,
            Height = 0,
        });
        listener.AddHook((IntPtr _, int message, IntPtr _, IntPtr _, ref bool _) =>
        {
            if (message == TaskbarCreated)
                action();
            return IntPtr.Zero;
        });
        return listener;
    }

    private static IntPtr StayAtBottom(IntPtr hwnd, int message, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (message == WM_WINDOWPOSCHANGING)
        {
            var position = Marshal.PtrToStructure<WindowPos>(lParam);
            position.InsertAfter = HWND_BOTTOM;
            position.Flags &= ~SWP_NOZORDER;
            Marshal.StructureToPtr(position, lParam, false);
        }

        return IntPtr.Zero;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct WindowPos
    {
        public IntPtr Handle;
        public IntPtr InsertAfter;
        public int X;
        public int Y;
        public int Width;
        public int Height;
        public uint Flags;
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr FindWindow(string className, string? windowName);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int RegisterWindowMessage(string name);

    [DllImport("user32.dll", EntryPoint = "GetWindowLongW")]
    private static extern int GetWindowLong(IntPtr handle, int index);

    [DllImport("user32.dll", EntryPoint = "SetWindowLongW")]
    private static extern int SetWindowLong(IntPtr handle, int index, int value);

    [DllImport("user32.dll")]
    private static extern bool SetWindowPos(
        IntPtr handle, IntPtr insertAfter, int x, int y, int width, int height, uint flags);

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr handle, int attribute, ref int value, int size);
}
