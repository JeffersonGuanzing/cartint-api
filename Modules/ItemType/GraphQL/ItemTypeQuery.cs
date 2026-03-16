using cartint_api.Models.Entities;
using cartint_api.Modules.ItemType.Features;
using HotChocolate.Types;

namespace cartint_api.Modules.GraphQL.Queries;

public partial class Query
{
    [UseOffsetPaging]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<item_type> GetItemTypePaginated(
        [Service] ItemTypeService _service,
        CancellationToken cancellationToken
        )
    {
        return _service.GetQueryable(cancellationToken);
    }

    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<item_type> GetItemTypeAll(
        [Service] ItemTypeService _service,
        CancellationToken cancellationToken
        )
    {
        return _service.GetQueryable(cancellationToken);
    }

    [UseFirstOrDefault]
    [UseProjection]
    [UseFiltering]
    public IQueryable<item_type> GetItemTypeSingle(
        [Service] ItemTypeService _service,
        CancellationToken cancellationToken
        )
    {
        return _service.GetQueryable(cancellationToken);
    }
}
