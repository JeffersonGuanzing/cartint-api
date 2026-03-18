using AutoMapper;
using cartint_api.Models.Entities;
using cartint_api.Modules.Vehicle.DTO;

namespace cartint_api.Modules.Vehicle.Features
{
    public class VehicleMapper : Profile
    {
        public VehicleMapper()
        {
            CreateMap<VehicleDTO, vehicles>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
