using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Repositories;

namespace cartint_api.Modules.Booking.Features
{
    public class BookingRepository(CarTintContext context): BaseRepository<bookings>(context)
    {
    }
}
