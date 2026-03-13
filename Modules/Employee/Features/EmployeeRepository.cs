using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Repositories;

namespace cartint_api.Modules.Employee.Features
{
    public class EmployeeRepository(CarTintContext context): BaseRepository<employees>(context)
    {
    }
}
