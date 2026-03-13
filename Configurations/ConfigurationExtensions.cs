using Azure.Identity;
using Microsoft.AspNetCore.ResponseCompression;
using System.IO.Compression;

namespace cartint_api.Configurations;

public static class ConfigurationExtensions
{
    public static IConfigurationBuilder AddAppConfiguration(this IConfigurationBuilder builder, IWebHostEnvironment environment)
    {
        return builder
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", false, true)
            .AddJsonFile($"appsettings.{environment.EnvironmentName}.json", true, true)
            .AddEnvironmentVariables();
    }

    public static IConfigurationBuilder AddSecrets(this IConfigurationBuilder builder, IWebHostEnvironment environment, IConfiguration tempConfig)
    {
        if (environment.IsDevelopment())
        {
            builder.AddUserSecrets<Program>();
        }
        else
        {
            var keyVaultUri = tempConfig.GetValue<string>("KeyVault:Uri") 
                              ?? tempConfig.GetValue<string>("secrets_uri");
            
            if (!string.IsNullOrEmpty(keyVaultUri))
            {
                builder.AddAzureKeyVault(
                    new Uri(keyVaultUri),
                    new DefaultAzureCredential()
                );
            }
            else
            {
                throw new InvalidOperationException("Key Vault URI is not configured. Please set 'KeyVault:Uri' in appsettings or 'secrets_uri' in environment variables.");
            }
        }

        return builder;
    }
}