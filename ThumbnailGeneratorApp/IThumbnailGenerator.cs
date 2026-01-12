namespace ThumbnailGeneratorApp;

public interface IThumbnailGenerator
{
    Task<byte[]> RunAsync(Stream imageStream);
}
