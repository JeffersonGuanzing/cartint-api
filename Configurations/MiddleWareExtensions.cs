using HotChocolate.AspNetCore;

namespace cartint_api.Configurations;

public static class MiddleWareExtensions
{
    public static WebApplication ConfigureMiddleware(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "CAR TINT API V1"));
            app.UseGraphQLVoyager();
            app.MapGraphQL().WithOptions(new GraphQLServerOptions
            {
                Tool = { Enable = true }
            });
        }
        else
        {
            app.MapGraphQL().WithOptions(new GraphQLServerOptions
            {
                Tool = { Enable = false }
            });
        }

        app.UseForwardedHeaders(new ForwardedHeadersOptions
        {
            ForwardedHeaders = Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedFor | Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedProto
        });
        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseCors("CorsPolicy");
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllerRoute("api", "{controller=Home}/{action=Index}/{id?}");
        app.MapControllerRoute("api", "api/{controller}/{action}/{id?}");
        app.MapSignalRHubs();

        return app;
    }
}
