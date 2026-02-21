using cartint_api.Modules.GraphQL.Mutations;
using cartint_api.Modules.GraphQL.Queries;
using HotChocolate.Data.Filters;
using HotChocolate.Types.NodaTime;
using NodaTime;

namespace cartint_api.Configurations;

public static class GraphQLExtensions
{
    public static IServiceCollection AddGraphQLServices(this IServiceCollection services)
    {
        services.AddGraphQLServer()
            .ModifyRequestOptions(options =>
            {
                options.ExecutionTimeout = TimeSpan.FromMinutes(10);
                options.IncludeExceptionDetails = true;
            })
            .ModifyOptions(options =>
            {
                options.EnableDefer = true;
            })
            .ModifyCostOptions(options =>
            {
                options.EnforceCostLimits = false;
                options.ApplyCostDefaults = true;
            })
            .ModifyPagingOptions(options =>
            {
                options.DefaultPageSize = 10;
                options.MaxPageSize = 2000;
                options.IncludeTotalCount = true;
            })
            .AddType(new UuidType('D'))
            .AddType<InstantType>()
            .AddType<DateTimeZoneType>()
            .AddType<HotChocolate.Types.NodaTime.LocalDateType>()
            .AddType<HotChocolate.Types.NodaTime.LocalTimeType>()
            .AddType<UploadType>()
            .AddQueryType<Query>()
            .AddMutationType<Mutation>()
            .AddSorting()
            .AddFiltering()
            .AddProjections()
            .AddAuthorization()
            .AddInMemorySubscriptions()
            .AddConvention<IFilterConvention>(new FilterConventionExtension(configure =>
            {
                configure.BindRuntimeType<Instant, ComparableOperationFilterInputType<Instant>>();
                configure.BindRuntimeType<Instant?, ComparableOperationFilterInputType<Instant?>>();
                configure.BindRuntimeType<DateTimeZone, ComparableOperationFilterInputType<DateTimeZone>>();
            }));

        return services;
    }
}
