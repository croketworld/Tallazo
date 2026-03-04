using System;
using System.Threading.Tasks;
using Windows.Graphics.Imaging;

namespace Tallazo.Services.CaptureModes
{
    public interface ICaptureMode
    {
        Task<SoftwareBitmap?> StartCaptureAsync();
        event Action<CaptureResult>? OnCaptureCompleted;
    }
}