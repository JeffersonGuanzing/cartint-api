using AutoMapper;
using cartint_api.Models.Entities;
using cartint_api.Modules.BookingServices.DTO;
using cartint_api.Modules.Employee.DTO;

namespace cartint_api.Modules.BookingServices.Features
{
    public class BookingServicesMapper : Profile
    {
        public BookingServicesMapper()
        {
            CreateMap<BookingServicesDTO, booking_services>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
