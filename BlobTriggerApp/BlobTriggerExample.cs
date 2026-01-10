using System.IO;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Azure.Storage.Blobs;

namespace CoP.Cloud.Functions;

public class BlobTriggerExample
{
    private readonly ILogger<BlobTriggerExample> _logger;

    public BlobTriggerExample(ILogger<BlobTriggerExample> logger)
    {
        _logger = logger;
    }

    [Function(nameof(BlobTriggerExample))]
    public async Task Run([BlobTrigger("samples-workitems/{name}", Connection = "BLOB_STORAGE_CONNECTION")] BlobClient blobClient, string name)
    {
        // using var blobStreamReader = new StreamReader(stream);
        // blobStreamReader.
        // var content = await blobStreamReader.ReadToEndAsync();
        // _logger.LogInformation("C# Blob trigger function Processed blob\n Name: {name} \n Data: {content}", name, content);


        _logger.LogInformation("Procesando archivo: {name}", name);

        // Obtener propiedades del blob

        var properties = await blobClient.GetPropertiesAsync();
        _logger.LogInformation("Tipo de contenido: {contentType}", properties.Value.ContentType);
        _logger.LogInformation("Tamaño: {size} bytes", properties.Value.ContentLength);

        // Procesar según el tipo de archivo
        if (name.EndsWith(".txt"))
        {
            var content = await blobClient.DownloadContentAsync();
            var textContent = content.Value.Content.ToString();
            _logger.LogInformation("Contenido del archivo de texto: {content}", textContent);
        }
        else if (name.EndsWith(".json"))
        {
            var content = await blobClient.DownloadContentAsync();
            var jsonContent = content.Value.Content.ToString();
            _logger.LogInformation("Archivo JSON procesado: {content}", jsonContent);
        }
        else
        {
            _logger.LogInformation("Archivo de tipo no específico procesado: {name}", name);
        }
    }
}