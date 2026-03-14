using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Repositories;

namespace cartint_api.Modules.Customers.Features
{
    public class CustomersRepository(CarTintContext context): BaseRepository<customers>(context)
    {
    }
}
