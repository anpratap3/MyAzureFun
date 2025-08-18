using AzureFundamentals.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace MyAzureFun;

public class OnUIRequestPostToQueueFunc(ILogger<OnUIRequestPostToQueueFunc> logger)
{
    private readonly ILogger<OnUIRequestPostToQueueFunc> _logger = logger;
    /// <summary>
    /// Output binding : function will write to the queue post process using AzureWebJobsStorage conn string from local settings
    /// queue sales-request-queue will be created automatically even if it is not created on azure portal
    /// </summary>
    /// <param name="req"></param>
    /// <returns></returns>
    [Function("OnUIRequestPostToQueueFunc")]
    [QueueOutput("sales-request-queue", Connection = "AzureWebJobsStorage")] 
    public async Task<SalesRequest> Run([HttpTrigger(AuthorizationLevel.Anonymous, "get", "post")] HttpRequest req)
    {
        string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
        SalesRequest? salesData = JsonConvert.DeserializeObject<SalesRequest>(requestBody);
        _logger.LogInformation("C# HTTP trigger function processed a request.");
        return salesData ?? new SalesRequest();
    }
}