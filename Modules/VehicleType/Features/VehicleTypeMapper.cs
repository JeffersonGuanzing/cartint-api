using AutoMapper;
using cartint_api.Models.Entities;
using cartint_api.Modules.Status.DTO;
using cartint_api.Modules.VehicleType.DTO;

namespace cartint_api.Modules.VehicleType.Features
{
    public class VehicleTypeMapper : Profile
    {
        public VehicleTypeMapper()
        {
            CreateMap<VehicleTypeDTO, vehicle_types>()
                .ForMember(dest => dest.booking_services, opt => opt.Ignore())
                .ForMember(dest => dest.vehicles, opt => opt.Ignore());

            CreateMap<VehicleTypeDTO, vehicle_types>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
