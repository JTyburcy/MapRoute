using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace MapRoute.Form_Rendering
{
    internal class WindowsStateManager : IWindowsStateManager
    {
        private Window? _window;
        private const int WM_GETMINMAXINFO = 0x0024;
        private const uint MONITOR_DEFAULTTONEAREST = 0x00000002;

        public void Attach(Window window)
        {
            _window = window;
            _window.SourceInitialized += (_, __) =>
            {
                var hwnd = new WindowInteropHelper(_window).Handle;
                var source = HwndSource.FromHwnd(hwnd);
                source?.AddHook(WndProc);
            };
        }

        public void CloseApplication()
        {
            _window?.Close();
        }

        public void MaximizeApplication()
        {
            if(_window == null)
                return;

            _window.WindowState = 
                _window.WindowState == WindowState.Maximized
                ? WindowState.Normal
                : WindowState.Maximized;
        }

        public void MinimizeApplication()
        {
            if(_window == null)    
                return;

            _window.WindowState = WindowState.Minimized;
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == WM_GETMINMAXINFO)
            {
                WmGetMinMaxInfo(hwnd, lParam);
                handled = true;
            }

            return IntPtr.Zero;
        }

        [DllImport("user32.dll")]
        private static extern IntPtr MonitorFromWindow(IntPtr handle, uint flags);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO lpmi);

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int x;
            public int y;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MINMAXINFO
        {
            public POINT ptReserved;
            public POINT ptMaxSize;
            public POINT ptMaxPosition;
            public POINT ptMinTrackSize;
            public POINT ptMaxTrackSize;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        private struct MONITORINFO
        {
            public int cbSize;
            public RECT rcMonitor;
            public RECT rcWork;
            public uint dwFlags;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        private static void WmGetMinMaxInfo(IntPtr hwnd, IntPtr lParam)
        {
            var mmi = Marshal.PtrToStructure<MINMAXINFO>(lParam);

            var monitor = MonitorFromWindow(hwnd, MONITOR_DEFAULTTONEAREST);
            if (monitor == IntPtr.Zero) return;

            var mi = new MONITORINFO();
            mi.cbSize = Marshal.SizeOf(typeof(MONITORINFO));

            if (!GetMonitorInfo(monitor, ref mi)) return;

            var rcWork = mi.rcWork;
            var rcMonitor = mi.rcMonitor;

            mmi.ptMaxPosition.x = rcWork.Left - rcMonitor.Left;
            mmi.ptMaxPosition.y = rcWork.Top - rcMonitor.Top;

            mmi.ptMaxSize.x = rcWork.Right - rcWork.Left;
            mmi.ptMaxSize.y = rcWork.Bottom - rcWork.Top;

            Marshal.StructureToPtr(mmi, lParam, true);
        }
    }
}
