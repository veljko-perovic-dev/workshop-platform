using Microsoft.Maui.Media;

namespace Workshop.UI.Camera;

/// <summary>Phone and tablet. The camera of the system opens, with everything the user is used to.</summary>
public class DeviceCamera : ICamera
{
    public async Task<byte[]?> TakePhotoAsync()
    {
        var photo = await MediaPicker.Default.CapturePhotoAsync();
        if (photo is null)
        {
            return null;
        }

        await using var stream = await photo.OpenReadAsync();
        using var memory = new MemoryStream();
        await stream.CopyToAsync(memory);

        return memory.ToArray();
    }
}
