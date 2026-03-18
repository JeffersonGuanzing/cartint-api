using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Repositories;

namespace cartint_api.Modules.Vehicle.Features
{
    public class VehicleRepository(CarTintContext context): BaseRepository<vehicles>(context)
    {
    }
}
