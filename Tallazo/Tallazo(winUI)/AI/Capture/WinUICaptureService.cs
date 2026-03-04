using SharpDX.Direct3D11;
using System;
using System.Threading.Tasks;
using Windows.Graphics;
using Windows.Graphics.Capture;
using Windows.Graphics.DirectX;
using Windows.Graphics.DirectX.Direct3D11;
using Windows.Graphics.Imaging;
using Windows.Storage.Streams;
using Win32Interop = Windows.Win32.Interop;
using System.Drawing.Imaging;

public class WinUICaptureService
{
    public async Task<SoftwareBitmap?> CaptureWindowAsync(IntPtr hWnd)
    {
        var item = GraphicsCaptureItem.TryCreateFromWindowId(new Windows.UI.WindowId(hWnd));
        return item != null ? await CaptureItemAsync(item) : null;
    }

    public async Task<SoftwareBitmap?> CaptureScreenAsync(int monitorIndex)
    {
        // Obtener DisplayId requiere interop o enumeración de MonitorInfo
        // Simplificación: Usar Picker si no hay ID directo, o interop para obtener HMONITOR -> DisplayId
        var item = GraphicsCaptureItem.TryCreateFromDisplayId(/* Lógica para obtener DisplayId desde monitorIndex */); 
        return item != null ? await CaptureItemAsync(item) : null;
    }

    public async Task<SoftwareBitmap?> CaptureRegionAsync(RectInt32 region)
    {
        // GrahpicsCaptureItem no soporta rectángulos directos sin sesión completa.
        // Se captura la pantalla completa y se recorta (Crop) después.
        var bitmap = await CaptureScreenAsync(0); // Monitor principal
        if (bitmap == null) return null;
        return CropBitmap(bitmap, region);
    }

    private async Task<SoftwareBitmap?> CaptureItemAsync(GraphicsCaptureItem item)
    {
        using var framePool = Direct3D11CaptureFramePool.Create(
            Direct3D11Helper.CreateSharpDXDevice(), 
            DirectXPixelFormat.B8G8R8A8UIntNormalized, 
            2, 
            item.Size
        );
        using var session = framePool.CreateCaptureSession(item);
        using var frame = await framePool.TryGetNextFrameAsync();
        if (frame == null) return null;
        
        using var texture = frame.Surface.AsDirect3D11Surface().As<Texture2D>();
        // Conversión a SoftwareBitmap requerida (omitiendo boilerplate de DX para brevedad)
        return await SoftwareBitmap.CreateCopyFromSurfaceAsync(frame.Surface);
    }

    private SoftwareBitmap CropBitmap(SoftwareBitmap source, RectInt32 region)
    {
        using var encoder = new InMemoryRandomAccessStream();
        // Lógica de crop usando BitmapEncoder o BufferCopy
        // Retorno simplificado
        return source; 
    }
}