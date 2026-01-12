# Generación automática de thumbnails con Azure Function Blob Trigger (.NET Isolated)

Este proyecto implementa una Azure Function que, al detectar la subida de una imagen a un contenedor de Azure Storage, genera automáticamente una miniatura (thumbnail) de la imagen y la almacena en otro contenedor. Además, envía un mensaje a una cola de Azure Storage notificando la generación exitosa del thumbnail.

## Caso de uso real

Este patrón es ampliamente utilizado en aplicaciones modernas donde se requiere procesar imágenes de manera automática y desacoplada, por ejemplo:

- **Plataformas de gestión de imágenes o galerías**: Al subir una imagen, se genera una miniatura para mostrar vistas previas rápidas sin cargar la imagen original.
- **Redes sociales**: Permite mostrar thumbnails en feeds o perfiles, optimizando el rendimiento y la experiencia de usuario.
- **Sistemas de almacenamiento documental**: Facilita la visualización de documentos escaneados o imágenes adjuntas.
- **Procesos de integración y automatización**: El mensaje en la cola puede ser consumido por otros servicios para realizar acciones adicionales, como indexar la imagen, enviar notificaciones, o iniciar flujos de trabajo.

## ¿Cómo funciona?

1. Un usuario o sistema sube una imagen al contenedor `cop-cloud-images` en Azure Blob Storage.
2. La función se activa automáticamente (Blob Trigger), procesa la imagen y genera una miniatura de 300x300 píxeles (máximo).
3. El thumbnail se guarda en el contenedor `cop-cloud-thumbnails` con el mismo nombre que la imagen original.
4. Se envía un mensaje a la cola `thumbnail-generation-queue` indicando el éxito de la operación.

---

## ¿Cómo funciona el Blob Trigger?

El Blob Trigger monitorea continuamente un contenedor de blobs y ejecuta la función cuando se detecta la carga de una nueva imagen. La función procesa la imagen, genera una miniatura y la almacena en otro contenedor. Simultáneamente, envía un mensaje a una cola para permitir el procesamiento posterior o la notificación de otros sistemas.

## Características principales

- **Procesamiento automático de imágenes**: Genera thumbnails al subir imágenes.
- **Salida múltiple**: Guarda el thumbnail en un blob y envía un mensaje a una cola.
- **Escalabilidad automática**: Se adapta al volumen de blobs subidos.
- **Integración con Azure Storage**: Utiliza blobs y colas de Azure.
- **Desacoplamiento de procesos**: Permite flujos de trabajo asíncronos mediante colas.

---

## Paso a paso: Crear y configurar la Azure Function Blob Trigger (.NET Isolated)

### 1. Estructura del proyecto

El proyecto se encuentra en la carpeta `ThumbnailGeneratorApp` y contiene los siguientes archivos relevantes:

- `ThumbnailGeneratorFunction.cs`: Lógica principal de la función.
- `Program.cs`: Configuración y registro de dependencias.
- `local.settings.json`: Configuración local de conexiones.
- `ThumbnailGeneratorApp.csproj`: Definición de dependencias NuGet.

---

### 2. Instalar los paquetes NuGet necesarios

Asegúrate de que tu archivo `.csproj` incluya los siguientes paquetes:

```xml
<PackageReference Include="Azure.Storage.Blobs" Version="12.27.0" />
<PackageReference Include="Azure.Storage.Queues" Version="12.25.0" />
<PackageReference Include="Microsoft.Azure.Functions.Worker" Version="2.51.0" />
<PackageReference Include="Microsoft.Azure.Functions.Worker.Extensions.Storage.Blobs" Version="6.8.0" />
<PackageReference Include="Microsoft.Azure.Functions.Worker.Extensions.Storage.Queues" Version="5.5.3" />
<PackageReference Include="SixLabors.ImageSharp" Version="3.1.12" />
```

---

### 3. Configurar el archivo `local.settings.json`

Ejemplo de configuración para desarrollo local:

```json
{
  "IsEncrypted": false,
  "Values": {
    "AzureWebJobsStorage": "UseDevelopmentStorage=true",
    "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated",
    "BLOB_STORAGE_CONNECTION": "UseDevelopmentStorage=true",
    "QUEUE_STORAGE_CONNECTION": "UseDevelopmentStorage=true"
  }
}
```

> **Nota**: Usa Azurite para emular Azure Storage localmente.

---

## 4. Construyendo la solución paso a paso

### 4.1. Definir una interfaz para desacoplar la lógica de generación de thumbnails

Antes de implementar cualquier lógica, es recomendable definir una interfaz. Esto permite desacoplar la función de la tecnología concreta utilizada para generar thumbnails. Así, podrías cambiar la implementación (por ejemplo, usar otra librería diferente a SixLabors) sin modificar el resto del código.

**Ventajas de usar una interfaz:**

- Permite cambiar la librería de procesamiento de imágenes fácilmente.
- Facilita las pruebas unitarias (puedes simular la interfaz).
- Mejora la mantenibilidad y escalabilidad del proyecto.

**Código:**

```csharp
namespace ThumbnailGeneratorApp;

public interface IThumbnailGenerator
{
	Task<byte[]> RunAsync(Stream imageStream);
}
```

---

### 4.2. Implementar la lógica de generación de thumbnails

Ahora creamos una implementación concreta de la interfaz, usando la librería [SixLabors.ImageSharp](https://docs.sixlabors.com/), que es una de las más populares y potentes para procesamiento de imágenes en .NET.

**¿Qué hace esta clase?**

- Recibe un stream de imagen.
- Redimensiona la imagen a un máximo de 300x300 píxeles.
- Devuelve el thumbnail como un array de bytes en formato JPEG.

**Código:**

```csharp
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
```

---

### 4.3. Definir el tipo de salida de la función

La función debe retornar tanto el thumbnail (como blob) como un mensaje en la cola. Para ello, se define una clase de salida con los atributos necesarios.

**¿Por qué es útil este tipo?**

- Permite retornar múltiples salidas desde una sola función.
- Facilita la integración con los bindings de Azure Functions.

**Código:**

```csharp
using Microsoft.Azure.Functions.Worker;

namespace ThumbnailGeneratorApp;

public class ThumbnailOutput
{
	[BlobOutput("cop-cloud-thumbnails/{name}", Connection = "BLOB_STORAGE_CONNECTION")]
	public byte[] Thumbnail { get; set; } = default!;

	[QueueOutput("thumbnail-generation-queue", Connection = "QUEUE_STORAGE_CONNECTION")]
	public string Message { get; set; } = default!;
}
```

---

### 4.4. Implementar la función Azure Blob Trigger

Finalmente, se implementa la función que orquesta todo el flujo: recibe la imagen, llama a la lógica de generación y retorna la salida.

**Explicación del flujo:**

- Se activa al subir una imagen al contenedor.
- Convierte el contenido a stream.
- Llama a la lógica desacoplada de generación de thumbnails.
- Retorna el thumbnail y el mensaje de éxito.

**Código:**

```csharp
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
	public async Task<ThumbnailOutput> Run(
		[BlobTrigger("cop-cloud-images/{name}", Connection = "BLOB_STORAGE_CONNECTION")] byte[] imageContent,
		string name)
	{
		using var imageStream = new MemoryStream(imageContent);
		var thumbnailBytes = await _thumbnailGenerator.RunAsync(imageStream);
		_logger.LogInformation("Thumbnail generado para la imagen {name}", name);
		return new ThumbnailOutput
		{
			Thumbnail = thumbnailBytes,
			Message = $"Thumbnail for {name} generated successfully."
		};
	}
}
```

---

### 4.5. Relación y flujo entre los componentes

- **La interfaz** define el contrato para la generación de thumbnails.
- **La implementación** realiza el procesamiento real usando SixLabors.
- **El tipo de salida** permite retornar el thumbnail y el mensaje de cola.
- **La función** orquesta el proceso y conecta todos los componentes.

---

---

### 5. Configuración de dependencias y telemetría (`Program.cs`)

El archivo `Program.cs` registra la implementación de `IThumbnailGenerator` y habilita Application Insights para monitoreo y diagnóstico:

```csharp
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ThumbnailGeneratorApp;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

builder.Services
	.AddApplicationInsightsTelemetryWorkerService()
	.ConfigureFunctionsApplicationInsights();

builder.Services.AddScoped<IThumbnailGenerator, ThumbnailGenerator>();

builder.Build().Run();
```

---

### 7. Configurar el entorno de desarrollo local

#### Iniciar Azurite (Emulador de Storage)

Abre **PowerShell** y ejecuta:

```powershell
npx azurite
```

#### Crear los contenedores y la cola usando Azure Storage Explorer

1. Abre **Microsoft Azure Storage Explorer**
2. Conecta al **Emulator - Default Ports**
3. Navega a **Blob Containers** y crea:
   - `cop-cloud-images` (para imágenes originales)
   - `cop-cloud-thumbnails` (para thumbnails generados)
4. Navega a **Queues** y crea:
   - `thumbnail-generation-queue`

---

### 8. Ejecutar y probar la función

#### Ejecutar la función localmente

Puedes ejecutar la función con Visual Studio o desde la terminal:

```powershell
dotnet build
dotnet run --project ThumbnailGeneratorApp/ThumbnailGeneratorApp.csproj
```

La función estará disponible en el puerto configurado (por defecto, `http://localhost:7071`).

#### Probar la función paso a paso

1. Sube una imagen (por ejemplo, `foto.jpg`) al contenedor `cop-cloud-images` usando Azure Storage Explorer.
2. La función generará automáticamente el thumbnail y lo guardará en `cop-cloud-thumbnails/foto.jpg`.
3. Se enviará un mensaje a la cola `thumbnail-generation-queue` con el texto: `"Thumbnail for foto.jpg generated successfully."`
4. Revisa el contenedor de thumbnails y la cola para verificar el resultado.
5. Consulta los logs en la consola para detalles del procesamiento y posibles errores.

---

### 9. Formato esperado de entrada y salida

- **Entrada**: Cualquier imagen (por ejemplo, JPEG, PNG) subida a `cop-cloud-images`.
- **Salida**:
  - Thumbnail en `cop-cloud-thumbnails/{name}` (mismo nombre que la imagen original).
  - Mensaje en la cola: `"Thumbnail for {name} generated successfully."`

---

## Solución de problemas comunes

### Azurite no se inicia automáticamente

Ejecuta manualmente en PowerShell:

```powershell
npx azurite
```

### El contenedor o la cola no existen

Usa Azure Storage Explorer para crear manualmente los contenedores y la cola requeridos.

### Errores de procesamiento de imágenes

Verifica que la imagen subida sea válida (no corrupta, formato soportado) y que la librería `SixLabors.ImageSharp` esté correctamente instalada. Consulta los logs para detalles de errores específicos.

---

## Recursos adicionales

- [Documentación oficial Azure Functions](https://learn.microsoft.com/azure/azure-functions/)
- [Azure Functions Blob Trigger](https://learn.microsoft.com/azure/azure-functions/functions-bindings-storage-blob-trigger)
- [SixLabors ImageSharp](https://docs.sixlabors.com/)
- [Azure Storage Explorer](https://learn.microsoft.com/azure/storage/common/storage-explorer)
