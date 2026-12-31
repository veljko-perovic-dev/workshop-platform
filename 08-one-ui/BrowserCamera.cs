using Microsoft.JSInterop;

namespace Workshop.UI.Camera;

/// <summary>Browser. .NET can't reach the camera from here, so a small script opens it and returns the picture.</summary>
public class BrowserCamera : ICamera
{
    private readonly IJSRuntime _js;

    public BrowserCamera(IJSRuntime js)
    {
        _js = js;
    }

    public async Task<byte[]?> TakePhotoAsync()
    {
        return await _js.InvokeAsync<byte[]?>("workshopCamera.takePhoto");
    }
}
