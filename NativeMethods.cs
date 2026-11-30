// Win32 surface for the control-panel preview. Raylib cannot draw into the HWND
// Windows hands to a screen saver, so ShowPreview renders off-screen and StretchBlts
// the picture in. LibraryImport generates the marshalling at compile time; bools are
// the 4-byte Win32 BOOL, not the 1-byte default.

using System.Runtime.InteropServices;

namespace GenesisTunnel;

static partial class NativeMethods
{
    internal const int StretchHalftone = 4;   // HALFTONE. Filters when the panel scales the preview.
    internal const int ColorOnColor = 3;      // COLORONCOLOR. Used when the DC rejects halftone.
    internal const int SrcCopy = 0x00CC0020;  // SRCCOPY
    internal const uint DibRgbColors = 0;     // DIB_RGB_COLORS

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool IsWindow(nint hWnd);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool GetClientRect(nint hWnd, out Rect rect);

    [LibraryImport("user32.dll", SetLastError = true)]
    internal static partial nint GetDC(nint hWnd);

    // 1 if the DC was released, 0 if it was not. Callers stop when this is 0 so a
    // stuck DC cannot leak once per frame for as long as the control panel is open.
    [LibraryImport("user32.dll", SetLastError = true)]
    internal static partial int ReleaseDC(nint hWnd, nint dc);

    [LibraryImport("gdi32.dll", SetLastError = true)]
    internal static partial nint CreateCompatibleDC(nint hdc);

    [LibraryImport("gdi32.dll", SetLastError = true)]
    internal static partial nint CreateDIBSection(nint hdc, ref BitmapInfo bmi, uint usage, out nint bits, nint section, uint offset);

    [LibraryImport("gdi32.dll", SetLastError = true)]
    internal static partial nint SelectObject(nint hdc, nint obj);

    [LibraryImport("gdi32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool DeleteObject(nint obj);

    [LibraryImport("gdi32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool DeleteDC(nint hdc);

    // The previous stretch mode, or 0 when the DC rejected the call.
    [LibraryImport("gdi32.dll", SetLastError = true)]
    internal static partial int SetStretchBltMode(nint hdc, int mode);

    [LibraryImport("gdi32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool StretchBlt(nint dest, int x, int y, int w, int h, nint src, int sx, int sy, int sw, int sh, int rop);

    // A bunch of stuff so we can handle previews as scrnsave.lib does it:
    // a WS_CHILD of the /p HWND, pumped until WM_DESTROY / WM_QUIT.

    internal const uint WsChild = 0x40000000, WsVisible = 0x10000000, WsClipChildren = 0x02000000;
    internal const uint WmDestroy = 0x0002, WmPaint = 0x000F, WmClose = 0x0010, WmEraseBkgnd = 0x0014, WmQuit = 0x0012;
    internal const uint PmRemove = 0x0001;
    internal const uint QsAllInput = 0x04FF;
    internal const int IdcArrow = 32512;
    internal const int BlackBrush = 4;

    [LibraryImport("kernel32.dll")]
    internal static partial nint GetModuleHandleW(nint name);

    [LibraryImport("user32.dll", SetLastError = true)]
    internal static partial ushort RegisterClassExW(ref WndClassEx wc);

    [LibraryImport("user32.dll", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    internal static partial nint CreateWindowExW(uint exStyle, nint classAtom, string name, uint style,
        int x, int y, int w, int h, nint parent, nint menu, nint instance, nint param);

    [LibraryImport("user32.dll")]
    internal static partial nint DefWindowProcW(nint hwnd, uint msg, nint wParam, nint lParam);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool DestroyWindow(nint hwnd);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool MoveWindow(nint hwnd, int x, int y, int w, int h, [MarshalAs(UnmanagedType.Bool)] bool repaint);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool IsWindowVisible(nint hwnd);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool ValidateRect(nint hwnd, nint rect);

    [LibraryImport("user32.dll")]
    internal static partial nint LoadCursorW(nint instance, nint name);

    [LibraryImport("gdi32.dll")]
    internal static partial nint GetStockObject(int index);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool PeekMessageW(out Msg msg, nint hwnd, uint min, uint max, uint remove);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool TranslateMessage(in Msg msg);

    [LibraryImport("user32.dll")]
    internal static partial nint DispatchMessageW(in Msg msg);

    [LibraryImport("user32.dll")]
    internal static partial void PostQuitMessage(int exitCode);

    // Sleeps until the timeout or until a message arrives, whichever is first.
    [LibraryImport("user32.dll")]
    internal static partial uint MsgWaitForMultipleObjects(uint count, nint handles,
        [MarshalAs(UnmanagedType.Bool)] bool waitAll, uint milliseconds, uint wakeMask);

    [StructLayout(LayoutKind.Sequential)]
    internal struct WndClassEx
    {
        public int cbSize;
        public uint style;
        public nint lpfnWndProc;
        public int cbClsExtra, cbWndExtra;
        public nint hInstance, hIcon, hCursor, hbrBackground, lpszMenuName, lpszClassName, hIconSm;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct Msg
    {
        public nint hwnd;
        public uint message;
        public nint wParam, lParam;
        public uint time;
        public int ptX, ptY;
        public uint lPrivate;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct Rect
    {
        public int Left, Top, Right, Bottom;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct BitmapInfoHeader
    {
        public int biSize, biWidth, biHeight;
        public short biPlanes, biBitCount;
        public int biCompression, biSizeImage, biXPelsPerMeter, biYPelsPerMeter, biClrUsed, biClrImportant;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct BitmapInfo
    {
        public BitmapInfoHeader bmiHeader;
    }
}
