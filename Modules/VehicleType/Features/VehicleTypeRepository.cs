using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Repositories;

namespace cartint_api.Modules.VehicleType.Features
{
    public class VehicleTypeRepository(CarTintContext context): BaseRepository<vehicle_types>(context)
    {
    }
}
