using cartint_api.Models.Entities;
using cartint_api.Modules.Role.Features;
using HotChocolate.Types;

namespace cartint_api.Modules.GraphQL.Queries;
public partial class Query
{
    [UseOffsetPaging]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public async Task<IQueryable<role>> GetRolePaginated(
        [Service] RoleService _service,
        CancellationToken cancellationToken
        )
    {
        var roles = await _service.GetCachedRolesAsync(cancellationToken);
        return roles.AsQueryable();
    }
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public async Task<IQueryable<role>> GetRoleAll(
        [Service] RoleService _service,
        CancellationToken cancellationToken
        )
    {
        var roles = await _service.GetCachedRolesAsync(cancellationToken);
        return roles.AsQueryable();
    }
    [UseFirstOrDefault]
    [UseProjection]
    [UseFiltering]
    public async Task<IQueryable<role>> GetRoleSingle(
        [Service] RoleService _service,
        CancellationToken cancellationToken
        )
    {
        var roles = await _service.GetCachedRolesAsync(cancellationToken);
        return roles.AsQueryable();
    }
}
