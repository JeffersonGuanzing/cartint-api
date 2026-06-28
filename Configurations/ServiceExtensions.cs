using cartint_api.Models.Classes.Helpers.Transaction;
using cartint_api.Models.Interfaces.Auxillary.Services;
using cartint_api.Models.Interfaces.Core.Services;
using cartint_api.Models.Interfaces.Core.Validators;
using cartint_api.Services.Auxillary.Builders;
using cartint_api.Services.Auxillary.Helpers;
using cartint_api.Services.Intermediary.KeyCloak;
using cartint_api.Services.Intermediary.Keycloack;
using System.Reflection;
using Keycloak.Net;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using cartint_api.Services.Builders;
using cartint_api.Models.Interfaces.Core.Repositories;
using Flurl.Http;
using System.Text.Json;

namespace cartint_api.Configurations;

public static class ServiceExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services,
     IConfiguration configuration)
    {
        return services
            .AddSingleton<KeycloakTokenReader>()
            .AddSingleton<IClockService, ClockService>()
            .AddSingleton(sp =>
            {
                var config = sp.GetRequiredService<IConfiguration>();

                var baseUrl = config["KeyCloak-BaseUrl"];
                var realm = config["KeyCloak-Realm"];
                var clientId = config["KeyCloak-ClientId"];
                var clientSecret = config["KeyCloak-ClientSecret"];

                var authBaseUrl = $"{baseUrl}/auth";

                Func<string> getToken = () =>
                {
                    var tokenUrl = $"{baseUrl}/auth/realms/{realm}/protocol/openid-connect/token";
                    // ↑ keep /auth here for the token URL only

                    var token = tokenUrl
                        .PostUrlEncodedAsync(new Dictionary<string, string>
                        {
                            ["grant_type"] = "client_credentials",
                            ["client_id"] = clientId,
                            ["client_secret"] = clientSecret
                        })
                        .ReceiveJson<dynamic>()
                        .GetAwaiter()
                        .GetResult();

                    return (string)token.access_token;
                };

                return new KeycloakClient(baseUrl, getToken); // ← no /auth here
            })
            .AddTransient<IClaimsTransformation, ClaimsTransformer>()
            .AddTransient<EmailService>()
            .AddTransient<ValidatorResponseBuilder>()
            .AddTransient(typeof(SpecificationBuilder<>))
            .AddScoped<IKeyCloakFactoryService, KeyCloakFactoryService>()
            //.AddScoped<IAzureBlobStorageService, AzureBlobStorageService>()
            .AddScoped<LinodeUploadService>();
    }

    public static IServiceCollection AddUnitOfWork<TContext>(this IServiceCollection services)
        where TContext : DbContext
    {
        services.AddScoped<IUnitOfWork, UnitOfWork<TContext>>();
        return services;
    }

    public static IServiceCollection AddControllerServices(this IServiceCollection services)
    {
        // Scan for all classes ending with "ControllerService"
        var assembly = Assembly.GetExecutingAssembly();
        var controllerServiceTypes = assembly.GetTypes()
            .Where(t => t.Name.EndsWith("ControllerService") &&
                       t.IsClass &&
                       !t.IsAbstract)
            .ToList();

        foreach (var serviceType in controllerServiceTypes)
        {
            services.AddScoped(serviceType);
        }

        // Keep manual registrations for specific controllers if needed
        //services.AddScoped<AzureController>();
        //services.AddScoped<LinodeController>();

        return services;
    }

    public static IServiceCollection AddCoreRepositories(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        // Find all repository implementations
        var repositoryTypes = assembly.GetTypes()
            .Where(t => t.IsClass &&
                       !t.IsAbstract &&
                       t.GetInterfaces().Any(i => i.Name.EndsWith("Repository")))
            .ToList();

        foreach (var implementationType in repositoryTypes)
        {
            // Find the interface this repository implements
            var interfaceType = implementationType.GetInterfaces()
                .FirstOrDefault(i => i.Name.EndsWith("Repository") && i.Name.StartsWith("I"));

            if (interfaceType != null)
            {
                services.AddScoped(interfaceType, implementationType);
            }
        }

        // Manually register repositories that inherit from BaseRepository but don't explicitly implement IRepository interface
        var baseRepositoryType = typeof(BaseRepository<>);
        var baseRepositoryImplementations = assembly.GetTypes()
            .Where(t => t.IsClass &&
                       !t.IsAbstract &&
                       t.BaseType != null &&
                       t.BaseType.IsGenericType &&
                       t.BaseType.GetGenericTypeDefinition() == baseRepositoryType)
            .ToList();

        foreach (var implementationType in baseRepositoryImplementations)
        {
            var baseType = implementationType.BaseType;
            var entityType = baseType.GetGenericArguments()[0];
            var repositoryInterfaceType = typeof(IRepository<>).MakeGenericType(entityType);
            services.AddScoped(repositoryInterfaceType, implementationType);
        }

        return services;
    }

    public static IServiceCollection AddCoreServices(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        // Find all service classes ending with "Service" (but not "ControllerService")
        var serviceTypes = assembly.GetTypes()
            .Where(t => t.IsClass &&
                       !t.IsAbstract &&
                       t.Name.EndsWith("Service") &&
                       !t.Name.EndsWith("ControllerService") &&
                       !t.Name.Contains("Infrastructure") && // Exclude infrastructure services
                       !t.Name.Contains("Auxiliary")) // Exclude auxiliary services
            .ToList();

        foreach (var serviceType in serviceTypes)
        {
            services.AddScoped(serviceType);
        }

        return services;
    }

    public static IServiceCollection AddResponseBuilders(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        // Register the generic ResponseBuilder
        services.AddScoped(typeof(ResponseBuilder<>));

        // Find all entity types from your Taxa namespace
        var entityTypes = assembly.GetTypes()
            .Where(t => t.Namespace?.Contains("Models.Entities.Taxa") == true &&
                       t.IsClass &&
                       !t.IsAbstract)
            .ToList();

        // Register ResponseBuilder for each entity type
        foreach (var entityType in entityTypes)
        {
            var responseBuilderType = typeof(ResponseBuilder<>).MakeGenericType(entityType);
            services.AddTransient(responseBuilderType);
        }

        return services;
    }

    public static IServiceCollection AddValidators(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        // Find all validator classes
        var validatorTypes = assembly.GetTypes()
            .Where(t => t.IsClass &&
                       !t.IsAbstract &&
                       t.Name.EndsWith("Validator"))
            .ToList();

        foreach (var validatorType in validatorTypes)
        {
            services.AddScoped(validatorType);
        }

        return services;
    }

    public static IServiceCollection AddValidationRules(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        // Find all validation rule implementations
        var ruleTypes = assembly.GetTypes()
            .Where(t => t.IsClass &&
                       !t.IsAbstract &&
                       t.GetInterfaces().Any(i => i.IsGenericType &&
                                                i.GetGenericTypeDefinition() == typeof(IValidationRule<>)))
            .ToList();

        foreach (var ruleType in ruleTypes)
        {
            // Get all IValidationRule<T> interfaces this class implements
            var interfaces = ruleType.GetInterfaces()
                .Where(i => i.IsGenericType &&
                           i.GetGenericTypeDefinition() == typeof(IValidationRule<>));

            foreach (var interfaceType in interfaces)
            {
                services.AddScoped(interfaceType, ruleType);
            }
        }

        return services;
    }

    public static IServiceCollection AddAutoMappers(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        // Find all mapper classes
        var mapperTypes = assembly.GetTypes()
            .Where(t => t.IsClass &&
                       !t.IsAbstract &&
                       t.Name.EndsWith("Mapper"))
            .ToList();

        // Add AutoMapper configuration for all mappers at once
        services.AddAutoMapper(mapperTypes.ToArray());

        // Register each mapper as scoped service
        foreach (var mapperType in mapperTypes)
        {
            services.AddScoped(mapperType);
        }

        return services;
    }

    // Alternative approach: More explicit assembly scanning with better filtering
    public static IServiceCollection AddServicesByConvention(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        // Register repositories
        RegisterByConvention(services, assembly,
            type => type.Name.EndsWith("Repository") && type.GetInterfaces().Any(i => i.Name.StartsWith("I")),
            ServiceLifetime.Scoped);

        // Register services (excluding specific types)
        RegisterByConvention(services, assembly,
            type => type.Name.EndsWith("Service") &&
                   !type.Name.EndsWith("ControllerService") &&
                   !IsInfrastructureService(type),
            ServiceLifetime.Scoped);

        // Register validators
        RegisterByConvention(services, assembly,
            type => type.Name.EndsWith("Validator"),
            ServiceLifetime.Scoped);

        return services;
    }

    private static void RegisterByConvention(IServiceCollection services, Assembly assembly,
        Func<Type, bool> predicate, ServiceLifetime lifetime)
    {
        var types = assembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && predicate(t))
            .ToList();

        foreach (var implementationType in types)
        {
            // Try to find a matching interface
            var interfaceType = implementationType.GetInterfaces()
                .FirstOrDefault(i => i.Name == $"I{implementationType.Name}");

            if (interfaceType != null)
            {
                // Register with interface
                services.Add(new ServiceDescriptor(interfaceType, implementationType, lifetime));
            }
            else
            {
                // Register as concrete type
                services.Add(new ServiceDescriptor(implementationType, implementationType, lifetime));
            }
        }
    }

    private static bool IsInfrastructureService(Type type)
    {
        return type.Namespace?.Contains("Infrastructure") == true ||
               type.Namespace?.Contains("Auxiliary") == true ||
               type.Name.Contains("Email") ||
               type.Name.Contains("Clock") ||
               type.Name.Contains("KeyCloak");
    }
}
