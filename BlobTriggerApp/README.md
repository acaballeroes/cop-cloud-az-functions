# Introducción a Azure Function Blob Trigger (.NET Isolated)

Una Azure Function con Blob Trigger permite ejecutar código automáticamente cuando se crea, actualiza o elimina un archivo en Azure Blob Storage. Es ideal para procesar archivos, generar thumbnails, validar contenido, y realizar operaciones automáticas sobre archivos almacenados.

## ¿Cómo funciona el Blob Trigger?

El Blob Trigger monitorea continuamente un contenedor de Azure Blob Storage y ejecuta la función cada vez que detecta cambios en los archivos. La función recibe información sobre el archivo modificado y puede procesarlo según sea necesario.

## Características principales

- **Procesamiento automático**: Se ejecuta cuando se detectan cambios en blobs.
- **Información del archivo**: Acceso al nombre, ruta, y metadatos del blob.
- **Escalabilidad automática**: Se adapta al volumen de archivos procesados.
- **Integración nativa**: Funciona directamente con Azure Storage.
- **Soporte múltiples formatos**: Puede procesar cualquier tipo de archivo.

---

## Paso a paso: Crear una Azure Function Blob Trigger (.NET Isolated) con VS Code

### 1. Prerrequisitos

Asegúrate de tener instalado:

- [Visual Studio Code](https://code.visualstudio.com/)
- [Azure Functions Extension for VS Code](https://marketplace.visualstudio.com/items?itemName=ms-azuretools.vscode-azurefunctions)
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download)
- [Azure Functions Core Tools](https://learn.microsoft.com/azure/azure-functions/functions-run-local)

```sh
npm install -g azure-functions-core-tools@4 --unsafe-perm true
```

---

### 2. Crear el proyecto de Azure Functions usando VS Code

1. **Abre VS Code** y navega a la carpeta donde quieres crear el proyecto.

2. **Abre la paleta de comandos**:

   - Presiona `Ctrl + Shift + P` (o `F1`)

3. **Ejecuta el comando**:

   ```
   Azure Functions: Create New Project
   ```

4. **Sigue los pasos del asistente**:
   - **Selecciona la carpeta**: Elige la carpeta actual o crea una nueva
   - **Selecciona el lenguaje**: `C#`
   - **Selecciona el runtime**: `.NET 9.0 Isolated (LTS)`
   - **Selecciona el template**: `Blob trigger`
   - **Nombre de la función**: `BlobTriggerExample`
   - **Namespace**: `CoP.Cloud.Functions` (o el que prefieras)
   - **Connection setting**: `AzureWebJobsStorage`
   - **Path**: `samples-workitems/{name}` (esto define el contenedor a monitorear)

---

### 3. Estructura del código generado

VS Code generará automáticamente el siguiente código:

```csharp
// filepath: BlobTriggerApp/BlobTriggerExample.cs
using Azure.Storage.Blobs;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace CoP.Cloud.Functions
{
    public class BlobTriggerExample
    {
        private readonly ILogger<BlobTriggerExample> _logger;

        public BlobTriggerExample(ILogger<BlobTriggerExample> logger)
        {
            _logger = logger;
        }

        [Function(nameof(BlobTriggerExample))]
        public async Task Run([BlobTrigger("samples-workitems/{name}",
            Connection = "AzureWebJobsStorage")] BlobClient blobClient, string name)
        {
            _logger.LogInformation("C# Blob trigger function processed blob\n Name: {name} \n Data: {data}",
                name, blobClient.Uri);

            // Aquí puedes agregar tu lógica de procesamiento
            var blobContent = await blobClient.DownloadContentAsync();
            _logger.LogInformation("Blob size: {size} bytes", blobContent.Value.Content.ToArray().Length);
        }
    }
}
```

---

### 4. Configurar el almacenamiento local con Azurite

Para probar localmente, necesitamos un emulador de Azure Storage:

1. **Instala Azurite localmente** (en la terminal de VS Code):

   ```sh
   npx azurite
   ```

2. **Alternativamente, instala Azurite globalmente**:

   ```sh
   npm install -g azurite
   azurite
   ```

3. **Verifica que esté funcionando**: Azurite debe mostrar que está ejecutándose en los puertos predeterminados (10000, 10001, 10002).

---

### 5. Crear el contenedor de almacenamiento

#### Opción A: Usando Azure Storage Explorer

1. **Descarga e instala** [Azure Storage Explorer](https://azure.microsoft.com/features/storage-explorer/)

2. **Conecta a Azurite**:

   - Abre Storage Explorer
   - Busca "Local & Attached" → "Storage Accounts" → "(Emulator - Default Ports)"

3. **Crea el contenedor**:
   - Navega a "Blob Containers"
   - Click derecho → "Create Blob Container"
   - Nombre: `samples-workitems`

#### Opción B: Usando VS Code con Azure Storage Extension

1. **Instala la extensión**: [Azure Storage](https://marketplace.visualstudio.com/items?itemName=ms-azuretools.vscode-azurestorage)

2. **Conecta a Azurite**:

   - Presiona `Ctrl + Shift + P`
   - Ejecuta: `Azure Storage: Attach to Local Emulator`

3. **Crea el contenedor**:
   - En el panel de Azure, expande "Storage"
   - Click derecho en "Blob Containers" → "Create Blob Container"
   - Nombre: `samples-workitems`

---

### 6. Configurar las conexiones (local.settings.json)

Asegúrate de que tu archivo `local.settings.json` tenga la configuración correcta:

```json
{
  "IsEncrypted": false,
  "Values": {
    "AzureWebJobsStorage": "UseDevelopmentStorage=true",
    "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated"
  }
}
```

---

### 7. Ejecutar la función localmente

1. **Inicia Azurite** (si no está ejecutándose):

   ```sh
   npx azurite
   ```

2. **En VS Code, ejecuta la función**:

   - Presiona `F5` o
   - Presiona `Ctrl + Shift + P` → `Azure Functions: Start Debugging`
   - O usa la terminal:
     ```sh
     func start
     ```

3. **Verifica que la función esté ejecutándose**: Deberías ver en la consola que la función `BlobTriggerExample` está cargada y escuchando cambios en el contenedor.

---

### 8. Probar la función

1. **Sube un archivo al contenedor**:

   **Usando Azure Storage Explorer**:

   - Navega al contenedor `samples-workitems`
   - Click en "Upload" → "Upload Files"
   - Selecciona cualquier archivo de prueba

   **Usando la terminal**:

   ```sh
   # Crear un archivo de prueba
   echo "Hello Azure Functions!" > test.txt
   ```

2. **Observa los logs**: En la consola de VS Code deberías ver los logs de la función ejecutándose, mostrando:
   - Nombre del archivo procesado
   - URI del blob
   - Tamaño del archivo

---

### 9. Personalizar el procesamiento (opcional)

Puedes modificar la función para procesar diferentes tipos de archivos:

```csharp
// filepath: BlobTriggerApp/BlobTriggerExample.cs
[Function(nameof(BlobTriggerExample))]
public async Task Run([BlobTrigger("samples-workitems/{name}",
    Connection = "AzureWebJobsStorage")] BlobClient blobClient, string name)
{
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
```

---

### 10. Despliega a Azure (opcional)

Una vez que tengas la función funcionando localmente:

1. **Crea un Function App en Azure** (usando VS Code):

   - Presiona `Ctrl + Shift + P`
   - Ejecuta: `Azure Functions: Create Function App in Azure`

2. **Despliega la función**:

   - Presiona `Ctrl + Shift + P`
   - Ejecuta: `Azure Functions: Deploy to Function App`

3. **Configura el almacenamiento en Azure**: Cambia la connection string en la configuración del Function App para apuntar a tu cuenta real de Azure Storage.

---

## Patrones de Blob Path

Puedes usar diferentes patrones para monitorear archivos específicos:

- `samples-workitems/{name}`: Todos los archivos en el contenedor
- `samples-workitems/{name}.txt`: Solo archivos .txt
- `samples-workitems/images/{name}`: Solo archivos en la carpeta "images"
- `samples-workitems/{date}/{name}`: Archivos organizados por fecha

---

## Troubleshooting

### Problemas comunes:

1. **La función no se dispara**:

   - Verifica que Azurite esté ejecutándose
   - Confirma que el contenedor `samples-workitems` existe
   - Revisa la connection string en `local.settings.json`

2. **Error de conexión**:

   - Asegúrate de que `AzureWebJobsStorage` esté configurado correctamente
   - Para desarrollo local, usa: `"UseDevelopmentStorage=true"`

3. **Archivos no detectados**:
   - Verifica el path pattern en el atributo `[BlobTrigger]`
   - Confirma que estás subiendo archivos al contenedor correcto

---

## Recursos adicionales

- [Documentación oficial Azure Functions Blob Trigger](https://learn.microsoft.com/azure/azure-functions/functions-bindings-storage-blob-trigger)
- [Azure Storage Emulator (Azurite)](https://learn.microsoft.com/azure/storage/common/storage-use-azurite)
- [Azure Storage Explorer](https://azure.microsoft.com/features/storage-explorer/)
- [Ejemplo en GitHub](https://github.com/Azure/azure-functions-dotnet-worker/tree/main/samples/BlobTrigger)
