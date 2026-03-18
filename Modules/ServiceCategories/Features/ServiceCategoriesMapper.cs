using AutoMapper;
using cartint_api.Models.Entities;
using cartint_api.Modules.Employee.DTO;
using cartint_api.Modules.ServiceCategories.DTO;

namespace cartint_api.Modules.ServiceCategories.Features
{
    public class ServiceCategoriesMapper : Profile
    {
        public ServiceCategoriesMapper()
        {
            CreateMap<ServiceCategoriesDTO, service_categories>()
               .ForMember(dest => dest.services, opt => opt.Ignore());

            CreateMap<ServiceCategoriesDTO, service_categories>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
