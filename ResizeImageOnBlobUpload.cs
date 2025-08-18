using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

namespace MyAzureFun;

public class ResizeImageOnBlobUpload
{
    private readonly ILogger<ResizeImageOnBlobUpload> _logger;

    public ResizeImageOnBlobUpload(ILogger<ResizeImageOnBlobUpload> logger)
    {
        _logger = logger;
    }
    /// <summary>
    /// Using BlobOutput attribute (output binding) to save blob to mentioned blob container
    /// </summary>
    /// <param name="blobByte"></param>
    /// <param name="name"></param>
    /// <returns></returns>
    [Function(nameof(ResizeImageOnBlobUpload))]
    [BlobOutput("firstcontainer2/{name}")] // saving blob to this location
    public async Task Run([BlobTrigger("firstcontainer/{name}", Connection = "AzureWebJobsStorage")] byte[] blobByte, string name)
    {
        using var mStream = new MemoryStream(blobByte);
        //using SixLabors.ImageSharp to resize blob image
        using var image = Image.Load(mStream);
        image.Mutate(i => i.Resize(100, 100));
        using var outputStream = new MemoryStream();
        image.SaveAsJpeg(outputStream);
        outputStream.Position=0; //reset position 
        _logger.LogInformation("C# Blob trigger function Processed blob\n Name: {name} \n Data: {content}", name);
    }
}