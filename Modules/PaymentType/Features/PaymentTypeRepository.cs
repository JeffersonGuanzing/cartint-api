using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Repositories;

namespace cartint_api.Modules.PaymentType.Features
{
    public class PaymentTypeRepository(CarTintContext context): BaseRepository<payment_type>(context)
    {
    }
}
