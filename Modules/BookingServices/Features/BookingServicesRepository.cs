using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Repositories;

namespace cartint_api.Modules.BookingServices.Features
{
    public class BookingServicesRepository(CarTintContext context): BaseRepository<booking_services>(context)
    {
    }
}
