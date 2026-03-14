using cartint_api.Models.Entities;
using cartint_api.Modules.EmployeeSchedules.Features;
using HotChocolate.Types;

namespace cartint_api.Modules.GraphQL.Queries;

public partial class Query
{
    [UseOffsetPaging]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<employee_schedules> GetEmployeeSchedulesPaginated(
        [Service] EmployeeSchedulesService _service,
        CancellationToken cancellationToken
        )
    {
        return _service.GetQueryable(cancellationToken);
    }

    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<employee_schedules> GetEmployeeSchedulesAll(
        [Service] EmployeeSchedulesService _service,
        CancellationToken cancellationToken
        )
    {
        return _service.GetQueryable(cancellationToken);
    }

    [UseFirstOrDefault]
    [UseProjection]
    [UseFiltering]
    public IQueryable<employee_schedules> GetEmployeeSchedulesSingle(
        [Service] EmployeeSchedulesService _service,
        CancellationToken cancellationToken
        )
    {
        return _service.GetQueryable(cancellationToken);
    }
}
