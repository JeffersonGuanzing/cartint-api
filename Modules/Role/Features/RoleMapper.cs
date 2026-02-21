using AutoMapper;
using cartint_api.Models.Entities;
using cartint_api.Modules.Role.DTO;

namespace cartint_api.Modules.Role.Features
{
    public class RoleMapper: Profile
    {
        public RoleMapper()
        {
            CreateMap<RoleDTO, role>()
                .ForMember(dest => dest.employees, opt => opt.Ignore());

            CreateMap<RoleDTO, role>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
