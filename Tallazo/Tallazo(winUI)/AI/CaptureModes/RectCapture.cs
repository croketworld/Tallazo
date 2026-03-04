using System;
using System.Threading.Tasks;
using Windows.Graphics;
using Windows.Graphics.Imaging;

namespace Tallazo.Services.CaptureModes
{
    public class RectCapture : ICaptureMode
    {
        public event Action<CaptureResult>? OnCaptureCompleted;
        private PointInt32 _startPoint;
        private PointInt32 _endPoint;

        event Action<CaptureResult>? ICaptureMode.OnCaptureCompleted
        {
            add
            {
                throw new NotImplementedException();
            }

            remove
            {
                throw new NotImplementedException();
            }
        }

        public async Task<SoftwareBitmap?> StartCaptureAsync()
        {
            // Lanza OverlayWindow en modo Rect
            // Espera eventos de PointerPressed (Start) y PointerReleased (End)
            // Esta lógica se gestiona en el CodeBehind del OverlayWindow
            // Aquí se simula el retorno tras cerrar la selección
            var region = new RectInt32(_startPoint.X, _startPoint.Y, _endPoint.X - _startPoint.X, _endPoint.Y - _startPoint.Y);
            var result = new CaptureResult { Region = region };
            OnCaptureCompleted?.Invoke(result);
            return null; // La captura real la hace el Service tras cerrar overlay
        }

        public void RecordPoint(PointInt32 p, bool isStart)
        {
            if (isStart) _startPoint = p;
            else _endPoint = p;
        }

        Task<SoftwareBitmap?> ICaptureMode.StartCaptureAsync()
        {
            throw new NotImplementedException();
        }
    }
}