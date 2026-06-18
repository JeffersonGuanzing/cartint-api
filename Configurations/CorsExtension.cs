namespace cartint_api.Configurations
{
    public static class CorsExtension
    {
        public static IServiceCollection AddCustomCors(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy("CorsPolicy", builder =>
                {
                    var allowedOrigins = new[]
                    {
                    "https://localhost:4202", "http://localhost:4202",
                    "https://localhost:4201", "http://localhost:4201",
                    "https://localhost:4200", "http://localhost:4200",
                    "http://localhost:5500", "http://127.0.0.1:5500",
                    "https://polite-moss-022b94800.7.azurestaticapps.net", "http://polite-moss-022b94800.7.azurestaticapps.net"
                };

                    builder.WithOrigins(allowedOrigins)
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                });
            });

            return services;
        }
    }
}
