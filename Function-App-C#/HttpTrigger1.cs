using Azure.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace Company.Function;

public class HttpTrigger1
{
    private readonly ILogger<HttpTrigger1> _logger;

    public HttpTrigger1(ILogger<HttpTrigger1> logger)
    {
        _logger = logger;
    }

    [Function("HttpExample")]
    public IActionResult Run([HttpTrigger(AuthorizationLevel.Anonymous, "get", "post")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");
        return new OkObjectResult("Welcome to Azure Functions!");
    }

    [Function("PostExample")]
    public IActionResult PostExample([HttpTrigger(AuthorizationLevel.Anonymous, "post")] HttpRequest req)
    {
        var _ret = "";

        // Read the body as a string
        string requestBody = new StreamReader(req.Body).ReadToEnd();


        if (requestBody != "")
        {
            _logger.LogInformation(requestBody);
            _ret = $"{requestBody}";
        }
        else 
        {
            _ret = "Parameters are null.";
        }
        return new OkObjectResult(_ret);
    }
}

