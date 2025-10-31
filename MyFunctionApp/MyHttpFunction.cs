using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker.Http;
using System.Threading.Tasks;
using System.IO;
using System.Text.Json;

namespace MyFunctionApp;

public class MyHttpFunction
{
    private readonly ILogger<MyHttpFunction> _logger;

    public MyHttpFunction(ILogger<MyHttpFunction> logger)
    {
        _logger = logger;
    }

    [Function("MyHttpFunction")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", "get")] HttpRequestData req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");

        // Read body as string
        using var reader = new StreamReader(req.Body);
        string requestBody = await reader.ReadToEndAsync();

        // Parse JSON if available
        string name = "world";
        if (!string.IsNullOrWhiteSpace(requestBody))
        {
            try
            {
                var data = JsonSerializer.Deserialize<JsonElement>(requestBody);
                if (data.TryGetProperty("name", out var nameProp))
                    name = nameProp.GetString() ?? "world";
            }
            catch
            {
                // ignore malformed JSON
            }
        }

        var response = req.CreateResponse();
        await response.WriteStringAsync($"Hello, {name}!");
        return response;
    }
}
