using AutoMapper;
using cartint_api.Models.Entities;
using cartint_api.Modules.ServiceCategories.DTO;
using cartint_api.Modules.ServiceType.DTO;

namespace cartint_api.Modules.ServiceType.Features
{
    public class ServiceTypeMapper : Profile
    {
        public ServiceTypeMapper()
        {
            CreateMap<ServiceTypeDTO, service_type>()
               .ForMember(dest => dest.services, opt => opt.Ignore());

            CreateMap<ServiceTypeDTO, service_type>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
