using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Repositories;

namespace cartint_api.Modules.ServiceType.Features
{
    public class ServiceTypeRepository(CarTintContext context): BaseRepository<service_type>(context)
    {
    }
}
