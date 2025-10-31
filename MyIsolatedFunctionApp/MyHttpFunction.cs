using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using Newtonsoft.Json;
using System.Net;
using Microsoft.OpenApi.Models;

namespace MyIsolatedFunctionApp;

public class MyHttpFunction
{
    private readonly ILogger<MyHttpFunction> _logger;

    public MyHttpFunction(ILogger<MyHttpFunction> logger)
    {
        _logger = logger;
    }

    [Function("Run_Get")]
    [OpenApiOperation(operationId: nameof(Run_Get), tags: new[] { "HttpTrigger" }, Summary = "HttpTrigger", Description = "HttpTrigger")]
    [OpenApiResponseWithBody(statusCode: System.Net.HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(string), Summary = "User Response", Description = "UserRequest Response")]
    public async Task<IActionResult> Run_Get([HttpTrigger(AuthorizationLevel.Function, "get")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");
        return new OkObjectResult("Welcome to Azure Functions!");
    }

    [Function("Run_Post")]
    [OpenApiOperation(operationId: nameof(Run_Post), tags: new[] { "HttpTrigger" }, Summary = "HttpTrigger", Description = "HttpTrigger")]
    [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(RequestBody), Required = true, Description = "UserRequest")]
    [OpenApiResponseWithBody(statusCode: System.Net.HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(string), Summary = "User Response", Description = "UserRequest Response")]
    public async Task<IActionResult> Run_Post([HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequest req)
    {
        using var reader = new StreamReader(req.Body);
        var requestBody = await reader.ReadToEndAsync();
        _logger.LogInformation("Received POST request with body: {RequestBody}", requestBody);
        return new OkObjectResult($"Hello, you sent: {requestBody}");
    }

    [Function("Test_Get_one")]
    [OpenApiOperation(operationId: nameof(Test_Get_one), tags: new[] { "HttpTrigger" }, Summary = "TestFunction", Description = "TestFunction")]
    [OpenApiParameter(name: "id", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
    [OpenApiResponseWithBody(statusCode: System.Net.HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(TestResponse), Summary = "Restful API response", Description = "Restful API response")]
    public async Task<IActionResult> Test_Get_one([HttpTrigger(AuthorizationLevel.Function, "get")] HttpRequest req)
    {
        var client = new HttpClient();
        HttpRequestMessage request;
        HttpResponseMessage response;

        string id = req.Query["id"];
        if (!string.IsNullOrEmpty(id))
        {
            request = new HttpRequestMessage(HttpMethod.Get, $"https://api.restful-api.dev/objects/{id}");
            response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();

            TestResponse testResponses = JsonConvert.DeserializeObject<TestResponse>(await response.Content.ReadAsStringAsync());

            return new OkObjectResult(testResponses);
        }
        
        return new BadRequestObjectResult("Please provide an 'id' query parameter.");
    }

    [Function("Test_Get")]
    [OpenApiOperation(operationId: nameof(Test_Get), tags: new[] { "HttpTrigger" }, Summary = "TestFunction", Description = "TestFunction")]
    [OpenApiResponseWithBody(statusCode: System.Net.HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(TestResponse), Summary = "Restful API response", Description = "Restful API response")]
    public async Task<IActionResult> Test_Get([HttpTrigger(AuthorizationLevel.Function, "get")] HttpRequest req)
    {
        var client = new HttpClient();
        HttpRequestMessage request;
        HttpResponseMessage response;

        request = new HttpRequestMessage(HttpMethod.Get, "https://api.restful-api.dev/objects");

        response = await client.SendAsync(request);
        response.EnsureSuccessStatusCode();

        List<TestResponse> testResponses = JsonConvert.DeserializeObject<List<TestResponse>>(await response.Content.ReadAsStringAsync());

        return new OkObjectResult(testResponses);
    }

    [Function("Test_Post")]
    [OpenApiOperation(operationId: nameof(Test_Post), tags: new[] { "HttpTrigger" }, Summary = "TestFunction", Description = "TestFunction")]
    [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(string), Required = false, Description = "Restful API Request")]
    [OpenApiResponseWithBody(statusCode: System.Net.HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(string), Summary = "Restful API response", Description = "Restful API response")]
    public async Task<IActionResult> Test_Post([HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequest req)
    {
        var client = new HttpClient();
        HttpRequestMessage request;
        HttpResponseMessage response;

        using var reader = new StreamReader(req.Body);
        var requestBody = await reader.ReadToEndAsync();
        request = new HttpRequestMessage(HttpMethod.Post, "https://api.restful-api.dev/objects");
        request.Content = new StringContent(requestBody, System.Text.Encoding.UTF8, "application/json");
        response = await client.SendAsync(request);
        response.EnsureSuccessStatusCode();

        _logger.LogInformation(await response.Content.ReadAsStringAsync());
        return new OkObjectResult(await response.Content.ReadAsStringAsync());
    }

    public class TestResponse
    {
        public string Id { get; set; }
        public string Name { get; set; }
        // "data" can contain variable keys and values
        public Dictionary<string, object> Data { get; set; }
    }
    public class RequestBody
    {
        public string Name { get; set; }
    }
}
