using cartint_api.Models.Entities;
using cartint_api.Modules.Employee.Features;
using HotChocolate.Types;

namespace cartint_api.Modules.Employee.GraphQL;

public partial class Query
{
    [UseOffsetPaging]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<employees> GetEmployeePaginated(
        [Service] EmployeeService _service,
        CancellationToken cancellationToken
        )
    {
        return _service.GetQueryable(cancellationToken);
    }

    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<employees> GetEmployeeAll(
        [Service] EmployeeService _service,
        CancellationToken cancellationToken
        )
    {
        return _service.GetQueryable(cancellationToken);
    }

    [UseFirstOrDefault]
    [UseProjection]
    [UseFiltering]
    public IQueryable<employees> GetEmployeeSingle(
        [Service] EmployeeService _service,
        CancellationToken cancellationToken
        )
    {
        return _service.GetQueryable(cancellationToken);
    }
}
