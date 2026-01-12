using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace ThumbnailGeneratorApp;

public class ThumbnailGeneratorFunction
{
    private readonly ILogger<ThumbnailGeneratorFunction> _logger;
    private readonly IThumbnailGenerator _thumbnailGenerator;

    public ThumbnailGeneratorFunction(ILogger<ThumbnailGeneratorFunction> logger, IThumbnailGenerator thumbnailGenerator)
    {
        _logger = logger;
        this._thumbnailGenerator = thumbnailGenerator;
    }

    [Function(nameof(ThumbnailGeneratorFunction))]
    public async Task<ThumbnailOutput> Run([BlobTrigger("cop-cloud-images/{name}", Connection = "BLOB_STORAGE_CONNECTION")] byte[] imageContent, string name)
    {
        var thumbnailGenerator = new ThumbnailGenerator(_logger);
        using var imageStream = new MemoryStream(imageContent);

        var thumbnailStream = await thumbnailGenerator.RunAsync(imageStream);

        _logger.LogInformation("C# Blob trigger function Processed blob\n Name: {name}", name);

        return new ThumbnailOutput
        {
            Thumbnail = thumbnailStream,
            Message = $"Thumbnail for {name} generated successfully."
        };
    }
}
