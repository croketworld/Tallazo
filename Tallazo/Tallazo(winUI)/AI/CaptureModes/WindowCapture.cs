using System;
using System.Threading.Tasks;
using Windows.Graphics;
using Windows.Graphics.Capture;
using Windows.Graphics.DirectX;
using Windows.Graphics.Imaging;

namespace Tallazo.Services.CaptureModes
{
    public class WindowCapture : ICaptureMode
    {
        public WindowCapture()
        {
        }

        public event Action<CaptureResult>? OnCaptureCompleted;

        public async Task<SoftwareBitmap?> StartCaptureAsync()
        {
            // Nota: Requiere selección de ventana previa (ej. WindowPicker)
            // Aquí asumimos que se pasa el hWnd o WindowId seleccionado.
            var item = await GraphicsCaptureItem.CreateFromVisual();
            if (item == null) return null;

            using var frame = await CaptureFrameAsync(item);
            var result = new CaptureResult { Bitmap = frame, Region = new RectInt32(0, 0, item.Size.Width, item.Size.Height) };
            OnCaptureCompleted?.Invoke(result);
            return frame;
        }

        private async Task<SoftwareBitmap> CaptureFrameAsync(GraphicsCaptureItem item)
        {
            using var device = Direct3D11CaptureFramePool.Create(item);
            // Implementación simplificada de captura directa
            // En producción usar GraphicsCaptureSession
            throw new NotImplementedException("Requiere implementación completa de Direct3D11CaptureFramePool");
        }
    }
}