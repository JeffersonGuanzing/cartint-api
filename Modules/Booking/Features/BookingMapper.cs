using AutoMapper;
using cartint_api.Models.Entities;
using cartint_api.Modules.Booking.DTO;

namespace cartint_api.Modules.Booking.Features
{
    public class BookingMapper: Profile
    {
        public BookingMapper() 
        {
            CreateMap<BookingDTO, bookings>()
                .ForMember(dest => dest.booking_services, opt => opt.Ignore())
                .ForMember(dest => dest.customer, opt => opt.Ignore())
                .ForMember(dest => dest.employee, opt => opt.Ignore())
                .ForMember(dest => dest.vehicle, opt => opt.Ignore())
                .ForMember(dest => dest.inventory_usage, opt => opt.Ignore())
                .ForMember(dest => dest.payment_status, opt => opt.Ignore())
                .ForMember(dest => dest.payments, opt => opt.Ignore())
                .ForMember(dest => dest.payments, opt => opt.Ignore())
                .ForMember(dest => dest.reviews, opt => opt.Ignore())
                .ForMember(dest => dest.status, opt => opt.Ignore());

            CreateMap<BookingDTO, bookings>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
