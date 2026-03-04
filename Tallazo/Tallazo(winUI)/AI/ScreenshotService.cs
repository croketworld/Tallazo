using System;
using System.Threading.Tasks;
using Tallazo.Services.CaptureModes;
using Windows.Graphics.Imaging;

namespace Tallazo.Services
{
    public class ScreenshotService
    {
        private readonly ICaptureMode _currentMode;
        private readonly OverlayWindow _overlay;

        public ScreenshotService()
        {
            _overlay = new OverlayWindow(); // Ventana transparente TopMost
            _currentMode = ScreenCapture;
        }

        public ICaptureMode Get_currentMode1()
        {
            return _currentMode;
        }

        public async Task<SoftwareBitmap?> CaptureAsync(string modeType, ICaptureMode _currentMode1)
        {
            _currentMode1 = modeType switch
            {
                "Window" => new WindowCapture(),
                "Screen" => new ScreenCapture(),
                "Rect" => new RectCapture(),
                "FreehandTrace" => new FreehandCapture(FreehandMode.Trace),
                "FreehandPolygon" => new FreehandCapture(FreehandMode.Polygon),
                _ => throw new ArgumentException("Modo no válido")
            };

            _currentMode.OnCaptureCompleted += HandleResult;

            if (modeType is "Rect" or "FreehandTrace" or "FreehandPolygon")
            {
                _overlay.SetMode(modeType);
                _overlay.Activate();
                // Esperar hasta que _overlay cierre la selección
                await _overlay.WaitForSelectionAsync();
            }

            return await _currentMode.StartCaptureAsync();
        }

        private void HandleResult(CaptureResult result)
        {
            // Procesar Bitmap con Crop según result.Region o result.PolygonPoints
            // Guardar o mostrar en UI principal
        }
    }
}