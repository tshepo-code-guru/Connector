using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using Connect.Core.Interfaces;
using Microsoft.Extensions.Options;

namespace Connect.Api.Services.Storage;

public class R2StorageService : IStorageService
{
    private readonly AmazonS3Client _s3;
    private readonly string _bucket;
    private readonly string _publicBaseUrl;

    public R2StorageService(IOptions<R2Options> options)
    {
        var opts = options.Value;
        _bucket        = opts.BucketName;
        _publicBaseUrl = opts.PublicBaseUrl.TrimEnd('/');

        var credentials = new BasicAWSCredentials(opts.AccessKeyId, opts.SecretAccessKey);
        var config      = new AmazonS3Config
        {
            ServiceURL            = opts.ServiceUrl,
            ForcePathStyle        = true,
            AuthenticationRegion  = "auto"
        };

        _s3 = new AmazonS3Client(credentials, config);
    }

    public async Task<string> UploadAsync(string key, Stream stream, string contentType, CancellationToken ct = default)
    {
        var request = new PutObjectRequest
        {
            BucketName       = _bucket,
            Key              = key,
            InputStream      = stream,
            ContentType      = contentType,
            AutoCloseStream  = false,
            UseChunkEncoding = false   // R2 doesn't support STREAMING-AWS4-HMAC-SHA256-PAYLOAD-TRAILER
        };

        await _s3.PutObjectAsync(request, ct);
        return $"{_publicBaseUrl}/{key}";
    }

    public async Task DeleteAsync(string key, CancellationToken ct = default)
    {
        await _s3.DeleteObjectAsync(_bucket, key, ct);
    }
}
