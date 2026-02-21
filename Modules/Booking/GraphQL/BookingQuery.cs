using cartint_api.Models.Entities;
using cartint_api.Modules.Booking.Features;
using HotChocolate.Types;

namespace cartint_api.Modules.GraphQL.Queries;

public partial class Query
{
    [UseOffsetPaging]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<bookings> GetBookingPaginated(
        [Service] BookingService _service,
        CancellationToken cancellationToken
        )
    {
        return _service.GetQueryable(cancellationToken);
    }

    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<bookings> GetBookingAll(
        [Service] BookingService _service,
        CancellationToken cancellationToken
        )
    {
        return _service.GetQueryable(cancellationToken);
    }

    [UseFirstOrDefault]
    [UseProjection]
    [UseFiltering]
    public IQueryable<bookings> GetBookingSingle(
        [Service] BookingService _service,
        CancellationToken cancellationToken
        )
    {
        return _service.GetQueryable(cancellationToken);
    }
}
