using System.Drawing;
using System.Runtime.InteropServices;
using Windows.Graphics.Imaging;
using Bitmap = System.Drawing.Bitmap;

public class Win32CaptureService
{
    [DllImport("user32.dll")]
    private static extern IntPtr GetDC(IntPtr hWnd);
    [DllImport("user32.dll")]
    private static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);
    [DllImport("gdi32.dll")]
    private static extern bool BitBlt(IntPtr hdcDest, int xDest, int yDest, int wDest, int hDest, IntPtr hdcSrc, int xSrc, int ySrc, int Rop);
    [DllImport("gdi32.dll")]
    private static extern IntPtr CreateCompatibleDC(IntPtr hdc);
    [DllImport("gdi32.dll")]
    private static extern IntPtr CreateCompatibleBitmap(IntPtr hdc, int nWidth, int nHeight);
    [DllImport("gdi32.dll")]
    private static extern IntPtr SelectObject(IntPtr hdc, IntPtr hgdiobj);
    [DllImport("gdi32.dll")]
    private static extern bool DeleteDC(IntPtr hdc);
    [DllImport("gdi32.dll")]
    private static extern bool DeleteObject(IntPtr hObject);

    // 1. Captura Pantalla
    public Bitmap CaptureScreen()
    {
        var bounds = SystemInformation.VirtualScreen;
        return CaptureRegion(bounds);
    }

    // 2. Captura Ventana
    public Bitmap CaptureWindow(IntPtr hWnd)
    {
        GetWindowRect(hWnd, out var rect);
        return CaptureRegion(new Rectangle(rect.Left, rect.Top, rect.Width, rect.Height));
    }

    // 3. Método Compartido (Público)
    public Bitmap CaptureRegion(Rectangle region)
    {
        IntPtr hdcScreen = GetDC(IntPtr.Zero);
        IntPtr hdcMem = CreateCompatibleDC(hdcScreen);
        IntPtr hBitmap = CreateCompatibleBitmap(hdcScreen, region.Width, region.Height);
        IntPtr hOld = SelectObject(hdcMem, hBitmap);

        BitBlt(hdcMem, 0, 0, region.Width, region.Height, hdcScreen, region.X, region.Y, 0x00CC0020); // SRCCOPY

        Bitmap result = Image.FromHbitmap(hBitmap);
        SelectObject(hdcMem, hOld);
        DeleteDC(hdcMem);
        ReleaseDC(IntPtr.Zero, hdcScreen);
        DeleteObject(hBitmap);
        return result;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct RECT { public int Left, Top, Right, Bottom; public int Width => Right - Left; public int Height => Bottom - Top; }
    [DllImport("user32.dll")]
    private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);
}