using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Repositories;

namespace cartint_api.Modules.Payments.Features
{
    public class PaymentsRepository(CarTintContext context): BaseRepository<payments>(context)
    {
    }
}
