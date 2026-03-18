using cartint_api.Models.Entities;
using cartint_api.Modules.Vehicle.Features;
using HotChocolate.Types;

namespace cartint_api.Modules.GraphQL.Queries;

public partial class Query
{
    [UseOffsetPaging]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<vehicles> GetVehiclePaginated(
        [Service] VehicleService _service,
        CancellationToken cancellationToken
        )
    {
        return _service.GetQueryable(cancellationToken);
    }

    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<vehicles> GetVehicleAll(
        [Service] VehicleService _service,
        CancellationToken cancellationToken
        )
    {
        return _service.GetQueryable(cancellationToken);
    }

    [UseFirstOrDefault]
    [UseProjection]
    [UseFiltering]
    public IQueryable<vehicles> GetVehicleSingle(
        [Service] VehicleService _service,
        CancellationToken cancellationToken
        )
    {
        return _service.GetQueryable(cancellationToken);
    }
}
