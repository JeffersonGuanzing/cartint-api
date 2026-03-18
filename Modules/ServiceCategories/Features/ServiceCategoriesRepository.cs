using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Repositories;

namespace cartint_api.Modules.ServiceCategories.Features
{
    public class ServiceCategoriesRepository(CarTintContext context): BaseRepository<service_categories>(context)
    {
    }
}
