using System;
using AzureFundamentals.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using MyAzureFun.Data;

namespace MyAzureFun;

public class UpdateStatusToComplete
{
    private readonly ILogger _logger;
    private readonly ApplicationDbContext _context;
    public UpdateStatusToComplete(ILoggerFactory loggerFactory, ApplicationDbContext context)
    {
        _logger = loggerFactory.CreateLogger<UpdateStatusToComplete>();
        _context = context;
    }

    [Function("UpdateStatusToComplete")]
    public void Run([TimerTrigger("0 */5 * * * *")] TimerInfo myTimer)
    {
        _logger.LogInformation("C# Timer trigger function executed at: {executionTime}", DateTime.Now);

        IEnumerable<SalesRequest> requests = _context.SalesRequests.Where(i => i.Status == "Imaged proccessed");
        foreach (SalesRequest request in requests)
        {
            request.Status = "Completed";
        }
        _context.SaveChanges();
    }
}