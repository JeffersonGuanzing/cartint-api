using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Repositories;

namespace cartint_api.Modules.PaymentStatus.Features
{
    public class PaymentStatusRepository(CarTintContext context): BaseRepository<payment_status>(context)
    {
    }
}
