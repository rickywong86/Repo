using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using Newtonsoft.Json;
using System.Net;

namespace MyIsolatedFunctionApp;

public class MyHttpFunction
{
    private readonly ILogger<MyHttpFunction> _logger;

    public MyHttpFunction(ILogger<MyHttpFunction> logger)
    {
        _logger = logger;
    }

    [Function("MyHttpFunction")]
    [OpenApiOperation(operationId: nameof(Run), tags: new[] { "HttpTrigger" }, Summary = "HttpTrigger", Description = "HttpTrigger")]
    [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(RequestBody), Required = true, Description = "UserRequest")]
    [OpenApiResponseWithBody(statusCode: System.Net.HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(string), Summary = "User Response", Description = "UserRequest Response")]
    public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Function, "get", "post")] HttpRequest req)
    {
        if (req.Method == HttpMethods.Post)
        {
            using var reader = new StreamReader(req.Body);
            var requestBody = await reader.ReadToEndAsync();
            _logger.LogInformation("Received POST request with body: {RequestBody}", requestBody);
            return new OkObjectResult($"Hello, you sent: {requestBody}");
        }
        _logger.LogInformation("C# HTTP trigger function processed a request.");
        return new OkObjectResult("Welcome to Azure Functions!");
    }

    [Function("TestFunction")]
    [OpenApiOperation(operationId: nameof(Test), tags: new[] { "HttpTrigger" }, Summary = "TestFunction", Description = "TestFunction")]
    [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(string), Required = false, Description = "Restful API Request")]
    [OpenApiResponseWithBody(statusCode: System.Net.HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(string), Summary = "Restful API response", Description = "Restful API response")]
    public async Task<IActionResult> Test([HttpTrigger(AuthorizationLevel.Function, "get", "post")] HttpRequest req)
    {
        var client = new HttpClient();
        HttpRequestMessage request;
        HttpResponseMessage response;

        if (req.Method == HttpMethods.Post)
        {
            using var reader = new StreamReader(req.Body);
            var requestBody = await reader.ReadToEndAsync();
            request = new HttpRequestMessage(HttpMethod.Post, "https://api.restful-api.dev/objects");
            request.Content = new StringContent(requestBody, System.Text.Encoding.UTF8, "application/json");
            response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();

            _logger.LogInformation(await response.Content.ReadAsStringAsync());
            return new OkObjectResult(await response.Content.ReadAsStringAsync());
        }
        request = new HttpRequestMessage(HttpMethod.Get, "https://api.restful-api.dev/objects");
        response = await client.SendAsync(request);
        response.EnsureSuccessStatusCode();
        string json = Newtonsoft.Json.JsonConvert.SerializeObject(await response.Content.ReadAsStringAsync(), Newtonsoft.Json.Formatting.Indented);
        _logger.LogInformation(json);
        return new OkObjectResult(json);
    }

    public class RequestBody
    {
        public string Name { get; set; }
    }
}
