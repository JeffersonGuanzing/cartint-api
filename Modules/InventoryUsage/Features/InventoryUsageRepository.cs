using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Repositories;

namespace cartint_api.Modules.InventoryUsage.Features
{
    public class InventoryUsageRepository(CarTintContext context): BaseRepository<inventory_usage>(context)
    {
    }
}
