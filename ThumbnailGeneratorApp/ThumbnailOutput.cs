using Microsoft.Azure.Functions.Worker;

namespace ThumbnailGeneratorApp;

public class ThumbnailOutput
{
    [BlobOutput("cop-cloud-thumbnails/{name}", Connection = "BLOB_STORAGE_CONNECTION")]
    public byte[] Thumbnail { get; set; } = default!;

    [QueueOutput("thumbnail-generation-queue", Connection = "QUEUE_STORAGE_CONNECTION")]
    public string Message { get; set; } = default!;
}
