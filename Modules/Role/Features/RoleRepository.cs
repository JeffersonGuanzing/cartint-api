using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Repositories;

namespace cartint_api.Modules.Role.Features
{
    public class RoleRepository(CarTintContext context): BaseRepository<role>(context) 
    {
    }
}
