# Introducción a Azure Function Timer Trigger (.NET Isolated)

Una Azure Function con Timer Trigger permite ejecutar código automáticamente en intervalos programados, sin intervención manual ni solicitudes externas. Es ideal para tareas recurrentes como limpieza de datos, envío de reportes, sincronización, etc.

## Características principales

- **Ejecución programada**: Basada en expresiones CRON.
- **Sin intervención manual**: No requiere solicitudes externas.
- **Escalabilidad automática**: Se adapta a la demanda.
- **Integración con Azure**: Fácil despliegue y monitorización.

---

## Paso a paso: Crear una Azure Function Timer Trigger (.NET Isolated) con Core Tools

### 1. Instala Azure Functions Core Tools

Si aún no lo tienes instalado:

```sh
npm install -g azure-functions-core-tools@4 --unsafe-perm true
```

---

### 2. Crea un nuevo proyecto de Azure Functions (.NET Isolated)

```sh
func init TimerTriggerApp --worker-runtime dotnet-isolated --target-framework net9.0
cd TimerTriggerApp
```

---

### 3. Crea la función Timer Trigger llamada `TimerTrigger`

```sh
func new --name TimerTriggerExample --template "Timer trigger"
```

#### Ejemplo de código generado

```csharp
// filepath: TimerTriggerApp/TimerTrigger.cs
// ...existing code...
[Function("TimerTriggerExample")]
public void Run([TimerTrigger("0 */5 * * * *"), ] TimerInfo myTimer)
{
    _logger.LogInformation("C# Timer trigger function executed at: {executionTime}", DateTime.Now);

    if (myTimer.ScheduleStatus is not null)
    {
        _logger.LogInformation("Next timer schedule at: {nextSchedule}", myTimer.ScheduleStatus.Next);
    }
}
// ...existing code...
```

---

### 4. Edita el código para ejecutar cada segundo y mostrar mensajes de log

Modifica el método `Run` en `TimerTrigger.cs`:

```csharp
// filepath: TimerTriggerApp/TimerTrigger.cs
// ...existing code...
public async Task Run([TimerTrigger("* * * * * *")] TimerInfo myTimer)
{
    _logger.LogInformation("C# Timer trigger function executed at: {executionTime}", DateTime.Now);

    if (myTimer.ScheduleStatus is not null)
    {
        _logger.LogInformation("Next timer schedule at: {nextSchedule}", myTimer.ScheduleStatus.Next);
    }
}
// ...existing code...
```

> Nota: La expresión CRON `"* * * * * *"` indica que la función se ejecuta **cada segundo**.

---

### 5. Ejecuta la función localmente

```sh
func start
```

Verás en la consola mensajes de log cada segundo mostrando la hora actual y la próxima ejecución.

---

### 6. Cambia la expresión para ejecutar cada 15 segundos (opcional)

Modifica el atributo `[TimerTrigger]` así:

```csharp
// filepath: TimerTriggerApp/TimerTrigger.cs
// ...existing code...
public async Task Run([TimerTrigger("*/15 * * * * *")] TimerInfo myTimer)
{
    _logger.LogInformation("C# Timer trigger function executed at: {executionTime}", DateTime.Now);

    if (myTimer.ScheduleStatus is not null)
    {
        _logger.LogInformation("Next timer schedule at: {nextSchedule}", myTimer.ScheduleStatus.Next);
    }
}
// ...existing code...
```

> Nota: `"*/15 * * * * *"` significa que la función se ejecuta cada 15 segundos.

Vuelve a ejecutar la función localmente con:

```sh
func start
```

---

### 7. Despliega a Azure (opcional)

```sh
func azure functionapp publish <NOMBRE_DE_TU_FUNCTION_APP>
```

---

## ¿Qué es una expresión CRON?

Una expresión CRON define la frecuencia de ejecución de una tarea programada. En Azure Functions, el formato es:

```contenido
{segundos} {minutos} {horas} {día del mes} {mes} {día de la semana}
```

Ejemplos:

- `"* * * * * *"`: Cada segundo.
- `"0 */5 * * * *"`: Cada 5 minutos.
- `"0 0 9 * * *"`: Todos los días a las 9:00 AM.

Más información:  
[Más información sobre expresiones NCRONTAB en Azure Functions](https://learn.microsoft.com/azure/azure-functions/functions-bindings-timer?tabs=python#ncrontab-expressions)

---

## Recursos adicionales

- [Documentación oficial Azure Functions](https://learn.microsoft.com/azure/azure-functions/)
- [Ejemplo en GitHub](https://github.com/Azure/azure-functions-dotnet-worker/tree/main/samples/TimerTrigger)
