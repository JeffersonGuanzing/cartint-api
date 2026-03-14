using AutoMapper;
using cartint_api.Models.Entities;
using cartint_api.Modules.Customers.DTO;
using cartint_api.Modules.Role.DTO;

namespace cartint_api.Modules.Customers.Features
{
    public class CustomersMapper : Profile
    {
        public CustomersMapper()
        {
            CreateMap<CustomersDTO, customers>()
                .ForMember(dest => dest.bookings, opt => opt.Ignore())
                .ForMember(dest => dest.reviews, opt => opt.Ignore())
                .ForMember(dest => dest.vehicles, opt => opt.Ignore());

            CreateMap<CustomersDTO, customers>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
