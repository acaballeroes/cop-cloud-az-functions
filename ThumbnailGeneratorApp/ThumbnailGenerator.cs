using Microsoft.Extensions.Logging;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

namespace ThumbnailGeneratorApp;

public class ThumbnailGenerator : IThumbnailGenerator
{
    private readonly ILogger<ThumbnailGeneratorFunction> _logger;

    public ThumbnailGenerator(ILogger<ThumbnailGeneratorFunction> logger)
    {
        this._logger = logger;
    }

    public async Task<byte[]> RunAsync(Stream imageStream)
    {
        var image = await Image.LoadAsync(imageStream);

        var thumbnailStream = new MemoryStream();

        var thumbnail = image.Clone(ctx => ctx.Resize(new ResizeOptions
        {
            Size = new Size(300, 300),
            Mode = ResizeMode.Max
        }));

        await thumbnail.SaveAsJpegAsync(thumbnailStream);

        thumbnailStream.Position = 0;

        return thumbnailStream.ToArray();
    }
}