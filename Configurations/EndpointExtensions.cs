namespace cartint_api.Configurations;

public static class EndpointExtensions
{
    public static IEndpointRouteBuilder MapSignalRHubs(this IEndpointRouteBuilder endpoints)
    {
        return endpoints;
    }
}
