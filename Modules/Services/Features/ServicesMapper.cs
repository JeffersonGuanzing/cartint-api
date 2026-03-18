using AutoMapper;
using cartint_api.Models.Entities;
using cartint_api.Modules.ServiceCategories.DTO;
using cartint_api.Modules.Services.DTO;

namespace cartint_api.Modules.Services.Features
{
    public class ServicesMapper : Profile
    {
        public ServicesMapper()
        {
            CreateMap<ServicesDTO, services>()
               .ForMember(dest => dest.booking_services, opt => opt.Ignore());

            CreateMap<ServicesDTO, services>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
