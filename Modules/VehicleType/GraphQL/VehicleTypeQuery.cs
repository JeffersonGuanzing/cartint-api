using cartint_api.Models.Entities;
using cartint_api.Modules.VehicleType.Features;
using HotChocolate.Types;

namespace cartint_api.Modules.GraphQL.Queries;

public partial class Query
{
    [UseOffsetPaging]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<vehicle_types> GetVehicleTypePaginated(
        [Service] VehicleTypeService _service,
        CancellationToken cancellationToken
        )
    {
        return _service.GetQueryable(cancellationToken);
    }

    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<vehicle_types> GetVehicleTypeAll(
        [Service] VehicleTypeService _service,
        CancellationToken cancellationToken
        )
    {
        return _service.GetQueryable(cancellationToken);
    }

    [UseFirstOrDefault]
    [UseProjection]
    [UseFiltering]
    public IQueryable<vehicle_types> GetVehicleTypeSingle(
        [Service] VehicleTypeService _service,
        CancellationToken cancellationToken
        )
    {
        return _service.GetQueryable(cancellationToken);
    }
}
