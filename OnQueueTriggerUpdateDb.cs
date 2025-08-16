using Azure.Storage.Queues.Models;
using AzureFundamentals.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using MyAzureFun.Data;
using Newtonsoft.Json;

namespace MyAzureFun;

public class OnQueueTriggerUpdateDb
{
    private readonly ILogger<OnQueueTriggerUpdateDb> _logger;
    private readonly ApplicationDbContext _context;
    public OnQueueTriggerUpdateDb(ILogger<OnQueueTriggerUpdateDb> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }
    /// <summary>
    /// This QueueTrigger updates Sql Db as soon as it receives a message in the queue
    /// </summary>
    /// <param name="message"></param>
    [Function(nameof(OnQueueTriggerUpdateDb))]
    public void Run([QueueTrigger("sales-request-queue")] QueueMessage message)
    {
        var queueMsg = message.Body.ToString();
        SalesRequest? salesRequest = JsonConvert.DeserializeObject<SalesRequest>(queueMsg);
        if (salesRequest == null)
        {
            _logger.LogWarning("Failed to deseralize message body");
        }
        salesRequest.Status = "Inprogress";
        _context.SalesRequests.Add(salesRequest);
        try
        {
            _context.SaveChanges();
        }
        catch (Exception ex) {
            var msg = ex.Message;
        }
        _logger.LogInformation("C# Queue trigger function processed: {messageText}", message.MessageText);
    }
}