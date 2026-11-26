using System;
using System.Runtime.InteropServices;

namespace FreePIE.Core.Plugins
{
    // Scripts position the cursor for other programs, so coordinates are physical pixels.
    // FreePIE itself is not DPI aware and would otherwise get coordinates scaled by Windows.
    static class PhysicalScreen
    {
        private const int SmXVirtualScreen = 76;
        private const int SmYVirtualScreen = 77;
        private const int SmCxVirtualScreen = 78;
        private const int SmCyVirtualScreen = 79;

        private static readonly IntPtr PerMonitorAware = new IntPtr(-3);
        private static bool dpiContextSupported = true;

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int X;
            public int Y;
        }

        [DllImport("user32.dll")]
        private static extern bool GetCursorPos(out POINT point);

        [DllImport("user32.dll")]
        private static extern int GetSystemMetrics(int index);

        [DllImport("user32.dll")]
        private static extern IntPtr SetThreadDpiAwarenessContext(IntPtr context);

        public static void GetCursorPosition(out int x, out int y)
        {
            var previous = EnterPhysicalPixels();
            try
            {
                POINT point;
                GetCursorPos(out point);
                x = point.X;
                y = point.Y;
            }
            finally
            {
                Leave(previous);
            }
        }

        public static void GetVirtualScreen(out int left, out int top, out int width, out int height)
        {
            var previous = EnterPhysicalPixels();
            try
            {
                left = GetSystemMetrics(SmXVirtualScreen);
                top = GetSystemMetrics(SmYVirtualScreen);
                width = GetSystemMetrics(SmCxVirtualScreen);
                height = GetSystemMetrics(SmCyVirtualScreen);
            }
            finally
            {
                Leave(previous);
            }
        }

        // Rounds up so that Windows, which truncates when mapping back to pixels, lands on the requested pixel
        public static int ToAbsolute(int pixel, int origin, int size)
        {
            var offset = Math.Max(0, Math.Min(size - 1, pixel - origin));
            return (int)(((long)offset * 65536 + size - 1) / size);
        }

        // SetThreadDpiAwarenessContext needs Windows 10 1607, older versions fall back to scaled coordinates
        private static IntPtr EnterPhysicalPixels()
        {
            if (!dpiContextSupported)
                return IntPtr.Zero;

            try
            {
                return SetThreadDpiAwarenessContext(PerMonitorAware);
            }
            catch (EntryPointNotFoundException)
            {
                dpiContextSupported = false;
                return IntPtr.Zero;
            }
        }

        private static void Leave(IntPtr previous)
        {
            if (previous != IntPtr.Zero)
                SetThreadDpiAwarenessContext(previous);
        }
    }
}
