using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Repositories;

namespace cartint_api.Modules.EmployeeSchedules.Features
{
    public class EmployeeSchedulesRepository(CarTintContext context): BaseRepository<employee_schedules>(context)
    {
    }
}
