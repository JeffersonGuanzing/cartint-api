using AutoMapper;
using cartint_api.Models.Entities;
using cartint_api.Modules.Status.DTO;

namespace cartint_api.Modules.Status.Features
{
    public class StatusMapper: Profile
    {
        public StatusMapper()
        {
            CreateMap<StatusDTO, status>()
                .ForMember(dest => dest.bookings, opt => opt.Ignore());

            CreateMap<StatusDTO, status>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
