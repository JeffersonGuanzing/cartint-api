using AutoMapper;
using cartint_api.Models.Entities;
using cartint_api.Modules.Inventory.DTO;
using cartint_api.Modules.Status.DTO;

namespace cartint_api.Modules.Inventory.Features
{
    public class InventoryMapper : Profile
    {
        public InventoryMapper()
        {
            CreateMap<InventoryDTO, inventory>()
                .ForMember(dest => dest.inventory_usage, opt => opt.Ignore());

            CreateMap<InventoryDTO, inventory>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
