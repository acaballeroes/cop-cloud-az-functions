# Introducción a Azure Function HTTP Trigger (.NET Isolated)

Una Azure Function con HTTP Trigger permite ejecutar código en respuesta a solicitudes HTTP. Es ideal para crear APIs, endpoints web y microservicios escalables en la nube.

## ¿Cómo funciona el HTTP Trigger?

El HTTP Trigger expone un endpoint HTTP que puede ser invocado mediante solicitudes GET, POST, etc. Azure Functions enruta la solicitud al método correspondiente.

## Características principales

- **Escalabilidad automática**: Se adapta a la demanda.
- **Modelo de programación sencillo**: Solo necesitas definir el método y los atributos.
- **Integración con Azure**: Fácil despliegue y monitorización.
- **Soporte para múltiples métodos HTTP**: GET, POST, etc.

---

## Paso a paso: Crear una Azure Function HTTP Trigger (.NET Isolated) con Core Tools

### 1. Instala Azure Functions Core Tools

Si no lo tienes instalado:

```sh
npm install -g azure-functions-core-tools@4 --unsafe-perm true
```

O descarga desde [Azure Functions Core Tools](https://learn.microsoft.com/azure/azure-functions/functions-run-local#install-the-azure-functions-core-tools).

---

### 2. Crea un nuevo proyecto de Azure Functions (.NET Isolated)

```sh
func init HttpTriggerApp --worker-runtime dotnet-isolated --target-framework net9.0
cd HttpTrigger
```

---

### 3. Crea la función HTTP Trigger llamada `HttpTrigger`

```sh
func new --template "HTTP Trigger" --name HttpTriggerExample --authlevel Anonymous
```

#### Ejemplo de código generado

```csharp
public class HttpTriggerApp
{
    private readonly ILogger<HttpTrigger> _logger;

    public HttpTrigger(ILogger<HttpTrigger> logger)
    {
        _logger = logger;
    }

    [Function("HttpTriggerExample")]
    public IActionResult Run([HttpTrigger(AuthorizationLevel.Anonymous, "get", "post")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");
        return new OkObjectResult("Welcome to Azure Functions CoP Cloud!");
    }
}
```

---

### 4. Ejecuta la función localmente

```sh
func start
```

---

### 5. Prueba la función

Abre el navegador o usa `curl` para acceder a la URL que aparece en la consola (por defecto suele ser `http://localhost:7071/api/HttpTrigger`).

---

### 6. Despliega a Azure (opcional)

```sh
func azure functionapp publish <NOMBRE_DE_TU_FUNCTION_APP>
```

---

## Recursos adicionales

- [Documentación oficial Azure Functions](https://learn.microsoft.com/azure/azure-functions/)
- [Ejemplo en GitHub](https://github.com/Azure/azure-functions-dotnet-worker)
