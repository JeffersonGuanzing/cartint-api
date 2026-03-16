using AutoMapper;
using cartint_api.Models.Entities;
using cartint_api.Modules.InventoryUsage.DTO;

namespace cartint_api.Modules.InventoryUsage.Features
{
    public class InventoryUsageMapper : Profile
    {
        public InventoryUsageMapper()
        {
            CreateMap<InventoryUsageDTO, inventory_usage>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
