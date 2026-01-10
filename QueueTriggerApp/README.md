# Introducción a Azure Function Queue Trigger (.NET Isolated) con SendGrid

Una Azure Function con Queue Trigger permite procesar mensajes automáticamente desde una cola de Azure Storage o Azure Service Bus. Es ideal para procesamiento asíncrono de tareas, notificaciones por correo electrónico, procesamiento de datos en segundo plano y arquitecturas basadas en eventos.

## ¿Cómo funciona el Queue Trigger?

El Queue Trigger monitorea continuamente una cola y ejecuta la función cuando hay mensajes disponibles. Los mensajes se procesan automáticamente y se eliminan de la cola tras un procesamiento exitoso.

## Características principales

- **Procesamiento asíncrono**: Procesa mensajes de forma independiente.
- **Escalabilidad automática**: Se adapta al volumen de mensajes en la cola.
- **Tolerancia a fallos**: Reintenta automáticamente en caso de errores.
- **Integración con Azure**: Fácil integración con otros servicios de Azure.
- **Poison message handling**: Manejo automático de mensajes problemáticos.

---

## Paso a paso: Crear una Azure Function Queue Trigger (.NET Isolated) con Visual Studio 2022

### 1. Crear el proyecto en Visual Studio 2022

1. Abre **Visual Studio 2022**
2. Selecciona **"Crear un nuevo proyecto"**
3. Busca y selecciona **"Azure Functions"**
4. Configura el proyecto:
   - **Nombre**: `QueueTriggerApp`
   - **Ubicación**: Tu directorio preferido
   - **Functions worker**: `.NET 9.0 Isolated (Long Term Support)`
   - **Function**: `Queue trigger`
   - **Storage Account**: `Storage Emulator`

---

### 2. Instalar los paquetes NuGet necesarios

Abre la **Consola del Administrador de paquetes** o usa **Administrar paquetes NuGet** e instala:

```powershell
Install-Package Microsoft.Azure.Functions.Worker.Extensions.SendGrid
Install-Package SendGrid
Install-Package SendGrid.Extensions.DependencyInjection
Install-Package Microsoft.Azure.Core.NewtonsoftJson
```

Tu archivo `.csproj` debería incluir:

```xml
<PackageReference Include="Microsoft.Azure.Functions.Worker.Extensions.SendGrid" Version="3.1.0" />
<PackageReference Include="SendGrid" Version="9.29.3" />
<PackageReference Include="SendGrid.Extensions.DependencyInjection" Version="1.0.1" />
<PackageReference Include="Microsoft.Azure.Core.NewtonsoftJson" Version="2.0.0" />
<PackageReference Include="Newtonsoft.Json" Version="13.0.4" />
```

---

### 3. Configurar el archivo `local.settings.json`

```json
{
  "IsEncrypted": false,
  "Values": {
    "AzureWebJobsStorage": "UseDevelopmentStorage=true",
    "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated",
    "QUEUE_STORAGE_CONNECTION": "UseDevelopmentStorage=true",
    "SENDGRID_API_KEY": "TU_API_KEY_DE_SENDGRID"
  }
}
```

> **Nota**: Reemplaza `TU_API_KEY_DE_SENDGRID` con tu API Key real de SendGrid.

---

### 4. Crear la extensión para serialización JSON (WorkerConfigurationExtensions.cs)

Crea el archivo `WorkerConfigurationExtensions.cs` para resolver problemas de serialización con SendGrid:

```csharp
using Azure.Core.Serialization;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace QueueTriggerApp
{
    public static class WorkerConfigurationExtensions
    {
        public static IFunctionsWorkerApplicationBuilder UseNewtonsoftJson(this IFunctionsWorkerApplicationBuilder builder)
        {
            builder.Services.Configure<WorkerOptions>(workerOptions =>
            {
                var settings = NewtonsoftJsonObjectSerializer.CreateJsonSerializerSettings();
                settings.ContractResolver = new CamelCasePropertyNamesContractResolver();
                settings.NullValueHandling = NullValueHandling.Ignore;

                workerOptions.Serializer = new NewtonsoftJsonObjectSerializer(settings);
            });

            return builder;
        }
    }
}
```

---

### 5. Actualizar Program.cs

Modifica `Program.cs` para incluir la configuración de Newtonsoft.Json:

```csharp
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using QueueTriggerApp;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

// Configurar Newtonsoft.Json para resolver problemas de serialización con SendGrid
builder.UseNewtonsoftJson();

builder.Services
    .AddApplicationInsightsTelemetryWorkerService()
    .ConfigureFunctionsApplicationInsights();

builder.Build().Run();
```

---

### 6. Crear la función Queue Trigger con SendGrid (QueueTriggerExample.cs)

```csharp
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using SendGrid.Helpers.Mail;

namespace QueueTriggerApp;

public class QueueTriggerExample
{
    private readonly ILogger<QueueTriggerExample> _logger;

    public QueueTriggerExample(ILogger<QueueTriggerExample> logger)
    {
        _logger = logger;
    }

    [Function(nameof(QueueTriggerExample))]
    [SendGridOutput(ApiKey = "SENDGRID_API_KEY")]
    public SendGridMessage Run([QueueTrigger("myqueue-items", Connection = "QUEUE_STORAGE_CONNECTION")] QueueMessage queueMessage)
    {
        _logger.LogInformation("C# Queue trigger function processed: {messageText}", queueMessage);

        var sendGridMessage = new SendGridMessage();
        sendGridMessage.From = new EmailAddress(queueMessage.From, "CoP Cloud");
        sendGridMessage.Subject = queueMessage.Subject;
        sendGridMessage.Contents = [new Content("text/html", queueMessage.HtmlBody)];
        sendGridMessage.AddTo(new EmailAddress(queueMessage.To));

        return sendGridMessage;
    }
}

public record QueueMessage(string From, string To, string Subject, string HtmlBody);
```

---

### 7. Configurar el entorno de desarrollo local

#### Iniciar Azurite (Storage Emulator)

Abre **PowerShell** y ejecuta:

```powershell
npx azurite
```

> **Nota**: Si Azurite no se inicia automáticamente al ejecutar la función, siempre puedes iniciarlo manualmente con este comando.

#### Crear la cola usando Azure Storage Explorer

1. Abre **Microsoft Azure Storage Explorer**
2. Conecta al **Emulator - Default Ports**
3. Navega a **Storage Accounts > Emulator > Queues**
4. Clic derecho y selecciona **"Create Queue"**
5. Nombra la cola: `myqueue-items`

---

### 8. Ejecutar y probar la función

#### Ejecutar la función localmente

En Visual Studio 2022:

1. Presiona **F5** o **Ctrl+F5**
2. La función se ejecutará en `http://localhost:7071`

#### Crear un mensaje de prueba en la cola

En **Azure Storage Explorer**:

1. Navega a la cola `myqueue-items`
2. Clic en **"Add Message"**
3. Pega este JSON como contenido del mensaje:

```json
{
  "from": "ingalexi@hotmail.com",
  "to": "ingalexi@gmail.com",
  "subject": "Queue Triggered Email",
  "htmlBody": "This email was triggered by a message in the queue: <b>CoP Cloud</b>"
}
```

4. Haz clic en **"OK"**

#### Verificar el resultado

1. La función procesará automáticamente el mensaje de la cola
2. Verás logs en la consola de Visual Studio
3. Se enviará un email a la dirección especificada en el campo `to`
4. El mensaje será eliminado automáticamente de la cola tras el procesamiento exitoso

---

### 9. Formato del mensaje JSON esperado

La función espera mensajes en la cola con el siguiente formato:

```json
{
  "from": "remitente@dominio.com",
  "to": "destinatario@dominio.com",
  "subject": "Asunto del email",
  "htmlBody": "Contenido HTML del email"
}
```

---

## Solución de problemas comunes

### Error de serialización con SendGrid

Si encuentras errores de serialización, asegúrate de:

1. Haber instalado `Microsoft.Azure.Core.NewtonsoftJson`
2. Haber creado `WorkerConfigurationExtensions.cs`
3. Haber llamado `builder.UseNewtonsoftJson()` en `Program.cs`

### Azurite no se inicia automáticamente

Ejecuta manualmente en PowerShell:

```powershell
npx azurite
```

### La cola no existe

Usa Azure Storage Explorer para crear manualmente la cola `myqueue-items`.

---

## Recursos adicionales

- [Documentación oficial Azure Functions](https://learn.microsoft.com/azure/azure-functions/)
- [SendGrid con Azure Functions](https://learn.microsoft.com/azure/azure-functions/functions-bindings-sendgrid)
- [Solución problemas serialización SendGrid](https://simonholman.dev/sendgrid-account-setup-and-domain-verification-with-azure-dns)
- [Ejemplo en GitHub](https://github.com/Azure/azure-functions-dotnet-worker/tree/main/samples/QueueTrigger)
