using cartint_api.Models.Entities;
using cartint_api.Modules.Reviews.Features;
using HotChocolate.Types;

namespace cartint_api.Modules.GraphQL.Queries;

public partial class Query
{
    [UseOffsetPaging]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<reviews> GetReviewsPaginated(
        [Service] ReviewsService _service,
        CancellationToken cancellationToken
        )
    {
        return _service.GetQueryable(cancellationToken);
    }

    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<reviews> GetReviewsAll(
        [Service] ReviewsService _service,
        CancellationToken cancellationToken
        )
    {
        return _service.GetQueryable(cancellationToken);
    }

    [UseFirstOrDefault]
    [UseProjection]
    [UseFiltering]
    public IQueryable<reviews> GetReviewsSingle(
        [Service] ReviewsService _service,
        CancellationToken cancellationToken
        )
    {
        return _service.GetQueryable(cancellationToken);
    }
}
