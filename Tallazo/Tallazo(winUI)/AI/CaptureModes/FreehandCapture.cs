using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Windows.Graphics;
using Windows.Graphics.Imaging;

namespace Tallazo.Services.CaptureModes
{
    public enum FreehandMode { Trace, Polygon }

    public class FreehandCapture : ICaptureMode
    {
        public event Action<CaptureResult>? OnCaptureCompleted;
        private readonly FreehandMode _mode;
        private readonly List<PointInt32> _points = new();

        public FreehandCapture(FreehandMode mode) => _mode = mode;

        public async Task<SoftwareBitmap?> StartCaptureAsync()
        {
            // Lanza OverlayWindow en modo Freehand
            // Espera cierre de trazado (doble click en Polygon o Release en Trace)
            var result = new CaptureResult
            {
                PolygonPoints = new List<PointInt32>(_points),
                Region = CalculateBounds(_points)
            };
            OnCaptureCompleted?.Invoke(result);
            return null;
        }

        public void AddPoint(PointInt32 p)
        {
            if (_mode == FreehandMode.Polygon)
            {
                // Lógica para Mode 4B: Permitir inserción y reajuste requiere UI compleja
                // Aquí se almacena el punto base
                _points.Add(p);

            }
            else
            {
                // Mode 4A: Trace continuo
                _points.Add(p);
            }
        }

        public void AdjustPoint(int index, PointInt32 newLocation)
        {
            if (_mode == FreehandMode.Polygon && index >= 0 && index < _points.Count)
                _points[index] = newLocation;
        }

        private RectInt32 CalculateBounds(List<PointInt32> pts)
        {
            if (pts.Count == 0) return new RectInt32();
            var minX = pts.Min(p => p.X);
            var minY = pts.Min(p => p.Y);
            var maxX = pts.Max(p => p.X);
            var maxY = pts.Max(p => p.Y);
            return new RectInt32(minX, minY, maxX - minX, maxY - minY);
        }
    }
}