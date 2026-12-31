namespace Workshop.UI.Camera;

/// <summary>
/// The page asks for a photo of the damage. How it is taken depends on where the page runs.
/// </summary>
public interface ICamera
{
    /// <summary>The photo as JPEG, or null if the user gave up.</summary>
    Task<byte[]?> TakePhotoAsync();
}
