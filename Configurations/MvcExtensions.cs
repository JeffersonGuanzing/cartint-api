using Newtonsoft.Json;

namespace cartint_api.Configurations;

public static class MvcExtensions
{
    public static IServiceCollection AddMvcServices(this IServiceCollection services)
    {
        services.AddControllers(options =>
        {
            options.SuppressAsyncSuffixInActionNames = false;
        })
            .AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ContractResolver = null;
                options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
            });

        services.AddHttpContextAccessor();
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();

        return services;
    }
}
