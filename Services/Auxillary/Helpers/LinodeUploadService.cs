using cartint_api.Models.Classes.Helpers.Transaction;
using Minio;
using Minio.DataModel.Args;

namespace cartint_api.Services.Auxillary.Helpers;

public class LinodeUploadService
{
    private readonly IConfiguration _configuration;
    private readonly IMinioClient _client;
    private readonly ILogger<LinodeUploadService> _logger;
    private readonly string _bucketName;
    private readonly string _endpoint;

    public LinodeUploadService(IConfiguration configuration, ILogger<LinodeUploadService> logger)
    {
        _configuration = configuration;
        _logger = logger;

        // Get configuration values
        string accessKey = _configuration["Linode-AccessKey"];
        string secretKey = _configuration["Linode-SecretKey"];
        _endpoint = _configuration["Linode-Endpoint"];
        _bucketName = _configuration["Linode-Bucket"];
        bool secure = bool.Parse(_configuration["Linode-Secure"] ?? "true");

        // Initialize the MinIO client
        _client = new MinioClient()
            .WithEndpoint(_endpoint)
            .WithCredentials(accessKey, secretKey)
            .WithSSL(secure)
            .Build();
    }

    public async Task<string> LinodeStore(LinodeBlob file)
    {
        if (file == null || file.file == null)
        {
            _logger.LogError("File data is null");
            return string.Empty;
        }

        try
        {
            // Get file extension and create a unique file name
            var fileExtension = file.file.Name.Substring(file.file.Name.LastIndexOf('.'));
            var fileName = $"{Guid.NewGuid()}_{file.blob_name}";

            using (var stream = file.file.OpenReadStream())
            {
                // Set metadata for the object
                var metaData = new Dictionary<string, string>
                    {
                        { "x-amz-acl", "private" }
                    };

                // Determine content type based on file extension
                string contentType = GetContentType(fileExtension);

                var putObjectArgs = new PutObjectArgs()
                    .WithBucket(_bucketName)
                    .WithObject(fileName)
                    .WithStreamData(stream)
                    .WithObjectSize(stream.Length)
                    .WithContentType(contentType)
                    .WithHeaders(metaData);

                await _client.PutObjectAsync(putObjectArgs);
                _logger.LogInformation($"Successfully uploaded {fileName}");

                return $"https://{_bucketName}.{_endpoint}/{fileName}";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error uploading file: {ex.Message}");
            return string.Empty;
        }
    }

    public async Task<string> GetPresignedUrlFromAssetUrl(string assetUrl)
    {
        try
        {
            Uri uri = new Uri(assetUrl);
            string objectKey = uri.AbsolutePath.TrimStart('/');

            objectKey = Uri.UnescapeDataString(objectKey);

            var args = new PresignedGetObjectArgs()
                .WithBucket(_bucketName)
                .WithObject(objectKey)
                .WithExpiry(60);

            string url = await _client.PresignedGetObjectAsync(args);
            return url;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error generating presigned URL: {ex.Message}");
            throw;
        }
    }

    private string GetContentType(string fileExtension)
    {
        return fileExtension.ToLower() switch
        {
            // ".jpg" or ".jpeg" => "image/jpeg",
            // ".png" => "image/png",
            // ".gif" => "image/gif",
            // ".pdf" => "application/pdf",
            // ".doc" or ".docx" => "application/msword",
            // ".xls" or ".xlsx" => "application/vnd.ms-excel",
            // ".mp4" => "video/mp4",
            _ => "application/octet-stream"
        };
    }
}