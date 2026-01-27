using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace cartint_api.Configurations;

public static class AuthenticationExtensions
{
    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, string keyCloakRealmUrl)
    {
        services.AddAuthorization();
        services.AddAuthentication(o =>
            {
                o.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                o.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            } 
        ).AddJwtBearer(config => {
            config.RequireHttpsMetadata = false;
            config.Authority = keyCloakRealmUrl; 
            config.IncludeErrorDetails = true;
            config.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateAudience = false,
                ValidateIssuerSigningKey = true,
                ValidateIssuer = true,
                ValidIssuer = keyCloakRealmUrl,
                ValidateLifetime = true
            };
            config.Events = new JwtBearerEvents
            {
                OnAuthenticationFailed = configAuthFailure =>
                {
                    Console.WriteLine(configAuthFailure.Exception);
                    return configAuthFailure.Response.WriteAsync(configAuthFailure.Exception.ToString());
                }
            };
        });

        return services;
    }
}
