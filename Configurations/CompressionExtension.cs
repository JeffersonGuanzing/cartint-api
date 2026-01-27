using System.IO.Compression;
using Microsoft.AspNetCore.ResponseCompression;

namespace cartint_api.Configurations;

public static class CompressionExtensions
{
    public static IServiceCollection AddResponseCompressionServices(this IServiceCollection services)
    {
        services.AddResponseCompression(options =>
        {
            options.Providers.Add<GzipCompressionProvider>();
        });

        services.Configure<GzipCompressionProviderOptions>(options =>
        {
            options.Level = CompressionLevel.Optimal;
        });

        return services;
    }
}