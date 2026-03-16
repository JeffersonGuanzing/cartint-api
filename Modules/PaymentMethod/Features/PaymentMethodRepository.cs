using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Repositories;

namespace cartint_api.Modules.PaymentMethod.Features
{
    public class PaymentMethodRepository(CarTintContext context): BaseRepository<payment_method>(context)
    {
    }
}
