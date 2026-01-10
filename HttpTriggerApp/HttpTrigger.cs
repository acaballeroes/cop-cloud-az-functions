using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Cop.Cloud.Functions;

public class HttpTriggerApp
{
    private readonly ILogger<HttpTriggerApp> _logger;

    public HttpTriggerApp(ILogger<HttpTriggerApp> logger)
    {
        _logger = logger;
    }

    [Function("HttpTrigger")]
    public IActionResult Run([HttpTrigger(AuthorizationLevel.Anonymous, "get", "post")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");
        return new OkObjectResult("Welcome to Azure Functions CoP Cloud!");
    }
}
