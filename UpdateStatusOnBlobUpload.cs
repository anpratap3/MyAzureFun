using System.IO;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using MyAzureFun.Data;

namespace MyAzureFun;

public class UpdateStatusOnBlobUpload
{
    private readonly ILogger<UpdateStatusOnBlobUpload> _logger;
    private readonly ApplicationDbContext _context;
    public UpdateStatusOnBlobUpload(ILogger<UpdateStatusOnBlobUpload> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }
    /// <summary>
    /// This Function triggers as soon as there is a file upload in the mentioned blob, retrieves file name(guid) 
    /// checks whether file file name exists in the database if yes then changes staus to complete
    /// </summary>
    /// <param name="blobByte"></param>
    /// <param name="name"></param>
    /// <returns></returns>
    [Function(nameof(UpdateStatusOnBlobUpload))]
    public async Task Run([BlobTrigger("firstcontainer2/{name}")] byte[] blobByte, string name)
    {
        var fileName = Path.GetFileNameWithoutExtension(name);
        var salesRequest = _context.SalesRequests.FirstOrDefault(i => i.Id == fileName);
        if (salesRequest != null)
        {
            salesRequest.Status = "Completed";
            _context.SaveChanges();
        }
        _logger.LogInformation("C# Blob trigger function Processed blob\n Name: {name} \n Data: {content}", name);
    }
}