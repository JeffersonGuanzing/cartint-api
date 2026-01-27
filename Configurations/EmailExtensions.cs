using Microsoft.Extensions.FileProviders;
using System.Net;
using System.Net.Mail;

namespace cartint_api.Configurations
{
    public static class EmailExtensions
    {
        public static IServiceCollection AddEmailServices(this IServiceCollection services,
           string fromAddress,
           string fromName,
           string smtpPassword,
           string smtpHost,
           int smtpPort)
        {
            services.AddFluentEmail(fromAddress, fromName)
                .AddLiquidRenderer(options =>
                {
                    options.FileProvider = new PhysicalFileProvider(
                        System.IO.Path.Combine(Directory.GetCurrentDirectory(), "Templates/Email"));
                })
                .AddSmtpSender(new SmtpClient
                {
                    Credentials = new NetworkCredential(fromAddress, smtpPassword),
                    Host = smtpHost,
                    Port = smtpPort,
                    EnableSsl = true
                });

            return services;
        }
    }
}
