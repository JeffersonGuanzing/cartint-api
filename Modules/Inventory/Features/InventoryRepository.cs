using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Repositories;

namespace cartint_api.Modules.Inventory.Features
{
    public class InventoryRepository(CarTintContext context): BaseRepository<inventory>(context)
    {
    }
}
