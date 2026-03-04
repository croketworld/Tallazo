using System.Collections.Generic;
using Windows.Graphics;
using Windows.Graphics.Imaging;

namespace Tallazo.Services.CaptureModes
{
    public class CaptureResult
    {
        public SoftwareBitmap? Bitmap { get; set; }
        public RectInt32 Region { get; set; }
        public List<PointInt32>? PolygonPoints { get; set; }
    }
}