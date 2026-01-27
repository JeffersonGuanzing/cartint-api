using cartint_api.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace cartint_api.Configurations;

public static class DatabaseExtensions
{
    public static IServiceCollection AddDatabaseServices(this IServiceCollection services,
        string connectionString,
        IWebHostEnvironment environment)
    {
        services.AddDbContextPool<CarTintContext>(options =>
        {
            options.UseSqlServer(connectionString, x => { x.UseNodaTime(); });
            if (environment.IsProduction()) return;
            options.EnableSensitiveDataLogging();
            options.UseLoggerFactory(LoggerFactory.Create(loggingBuilder => loggingBuilder.AddConsole()));
        });

        services.AddPooledDbContextFactory<CarTintContext>(options =>
        {
            options.UseSqlServer(connectionString, x => { x.UseNodaTime(); });
            if (environment.IsProduction()) return;
            options.EnableSensitiveDataLogging();
            options.UseLoggerFactory(LoggerFactory.Create(loggingBuilder => loggingBuilder.AddConsole()));
        });

        return services;
}
}
