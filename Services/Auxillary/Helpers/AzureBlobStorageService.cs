using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using cartint_api.Models.Classes.Responses.Controller;

namespace cartint_api.Services.Auxillary.Helpers;

public class AzureBlobStorageService 
{
    //private readonly IConfiguration _configuration;
    //private readonly BlobServiceClient _blobServiceClient;
    //private readonly string _mainContainer;

    //public AzureBlobStorageService(IConfiguration configuration)
    //{
    //    _configuration = configuration;
    //    string connectionString = _configuration["Azure-BlobStorage"];
    //    _mainContainer = _configuration["Azure-MainContainer"];
    //    _blobServiceClient = new BlobServiceClient(connectionString);
    //}

    //public async Task<FileUploadResult> UploadFileAsync(Stream fileStream, string fileName)
    //{
    //    var containerName = _mainContainer;

    //    if (fileStream == null)
    //    {
    //        throw new ArgumentNullException(nameof(fileStream));
    //    }

    //    if (string.IsNullOrEmpty(fileName))
    //    {
    //        throw new ArgumentException("File name cannot be empty", nameof(fileName));
    //    }

    //    if (string.IsNullOrEmpty(containerName))
    //    {
    //        throw new ArgumentException("Container name cannot be empty", nameof(containerName));
    //    }

    //    try
    //    {
    //        string extension = System.IO.Path.GetExtension(fileName).ToLowerInvariant();
    //        string contentType = GetContentType(extension);

    //        // Get container client
    //        BlobContainerClient containerClient = _blobServiceClient.GetBlobContainerClient(containerName);

    //        // Check if container exists
    //        await EnsureContainerExistsAsync(containerClient, containerName);

    //        // Generate unique blob name
    //        string uniqueBlobName = $"{Guid.NewGuid()}-{fileName}";

    //        // Get blob client
    //        BlobClient blobClient = containerClient.GetBlobClient(uniqueBlobName);

    //        // Set content type
    //        var blobHttpHeaders = new BlobHttpHeaders
    //        {
    //            ContentType = contentType
    //        };

    //        // Upload the file
    //        await blobClient.UploadAsync(fileStream, new BlobUploadOptions { HttpHeaders = blobHttpHeaders });

    //        return new FileUploadResult
    //        {
    //            Url = blobClient.Uri.ToString(),
    //            BlobName = uniqueBlobName
    //        };
    //    }
    //    catch (RequestFailedException ex) when (ex.Status == 404)
    //    {
    //        throw new InvalidOperationException($"Container '{containerName}' not found", ex);
    //    }
    //    catch (RequestFailedException ex) when (ex.Status == 403)
    //    {

    //        throw new UnauthorizedAccessException($"Access denied to container '{containerName}'", ex);
    //    }
    //    catch (RequestFailedException ex)
    //    {
    //        throw new InvalidOperationException($"Failed to upload file: {ex.Message}", ex);
    //    }
    //    catch (Exception ex)
    //    {
    //        throw new InvalidOperationException($"An error occurred while uploading the file: {ex.Message}", ex);
    //    }
    //}

    //public async Task<string> GetBlobSasUriAsync(string blobUrl = null, string blobName = null, int expiryInSeconds = 60)
    //{
    //    if (string.IsNullOrEmpty(blobUrl) && string.IsNullOrEmpty(blobName))
    //    {
    //        throw new ArgumentException("Either blobUrl or blobName must be provided.");
    //    }

    //    var containerName = _mainContainer;

    //    try
    //    {
    //        if (!string.IsNullOrEmpty(blobUrl))
    //        {
    //            // If blobUrl is provided, parse it to get container name and blob name
    //            Uri uri = new Uri(blobUrl);
    //            containerName = uri.Segments[1].TrimEnd('/');
    //            blobName = string.Join("", uri.Segments.AsSpan(2).ToArray());
    //        }

    //        if (string.IsNullOrEmpty(containerName) || string.IsNullOrEmpty(blobName))
    //        {
    //            throw new ArgumentException("Both containerName and blobName must be provided if blobUrl is not specified.");
    //        }

    //        expiryInSeconds = Math.Min(expiryInSeconds, 60); // Maximum 60 seconds

    //        // Get container and blob clients
    //        BlobContainerClient containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
    //        BlobClient blobClient = containerClient.GetBlobClient(blobName);

    //        // Check if blob exists
    //        bool exists = await blobClient.ExistsAsync();
    //        if (!exists)
    //        {
    //            throw new FileNotFoundException($"Blob {blobName} not found in container {containerName}");
    //        }

    //        // Create SAS builder
    //        var sasBuilder = new BlobSasBuilder
    //        {
    //            BlobContainerName = containerName,
    //            BlobName = blobName,
    //            Resource = "b", // b = blob
    //            ExpiresOn = DateTimeOffset.UtcNow.AddSeconds(expiryInSeconds)
    //        };

    //        // Set permissions (read-only)
    //        sasBuilder.SetPermissions(BlobSasPermissions.Read);

    //        // Generate SAS URI
    //        Uri sasUri = blobClient.GenerateSasUri(sasBuilder);

    //        return sasUri.ToString();
    //    }
    //    catch (RequestFailedException ex) when (ex.Status == 404)
    //    {
    //        throw new FileNotFoundException($"Blob {blobName} not found in container {containerName}", ex);
    //    }
    //    catch (RequestFailedException ex) when (ex.Status == 403)
    //    {
    //        throw new UnauthorizedAccessException($"Access denied to blob '{blobName}' in container '{containerName}'", ex);
    //    }
    //    catch (RequestFailedException ex)
    //    {
    //        throw new InvalidOperationException($"Failed to generate SAS URL: {ex.Message}", ex);
    //    }
    //    catch (Exception ex) when (!(ex is FileNotFoundException || ex is ArgumentException))
    //    {
    //        throw new InvalidOperationException($"An error occurred while generating the SAS URL: {ex.Message}", ex);
    //    }
    //}

    //private async Task EnsureContainerExistsAsync(BlobContainerClient containerClient, string containerName)
    //{
    //    bool containerExists = await containerClient.ExistsAsync();

    //    if (!containerExists)
    //    {
    //        throw new InvalidOperationException($"Container '{containerName}' does not exist in Azure Blob Storage.");
    //    }
    //}

    //private string GetContentType(string fileExtension)
    //{
    //    return fileExtension.ToLower() switch
    //    {
    //        ".jpg" or ".jpeg" => "image/jpeg",
    //        ".png" => "image/png",
    //        ".gif" => "image/gif",
    //        ".pdf" => "application/pdf",
    //        ".doc" or ".docx" => "application/msword",
    //        ".xls" or ".xlsx" => "application/vnd.ms-excel",
    //        ".mp4" => "video/mp4",
    //        _ => "application/octet-stream"
    //    };
    //}
}