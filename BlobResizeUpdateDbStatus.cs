using System.IO;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using MyAzureFun.Data;

namespace MyAzureFun;

public class BlobResizeUpdateDbStatus
{
    private readonly ILogger<BlobResizeUpdateDbStatus> _logger;
    private readonly ApplicationDbContext _context;
    public BlobResizeUpdateDbStatus(ILogger<BlobResizeUpdateDbStatus> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }
    /// <summary>
    /// Blob Trigger to update the request to Db once image is updated in the blob
    /// </summary>
    /// <param name="stream"></param>
    /// <param name="name"></param>
    /// <returns></returns>
    [Function(nameof(BlobResizeUpdateDbStatus))]
    public async Task Run([BlobTrigger("firstcontainer2/{name}")] Byte[] stream, string name)
    {
        var fielName = Path.GetFileNameWithoutExtension(name);
        var requestObj = _context.SalesRequests.FirstOrDefault(i => i.Id == fielName);
        if (requestObj != null)
        {
            requestObj.Status = "Image processed";
            _context.SaveChanges();
        }
        _logger.LogInformation("C# Blob trigger function Processed blob\n Name: {name} \n Data: {content}", name);
    }
}