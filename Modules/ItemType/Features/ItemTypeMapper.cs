using AutoMapper;
using cartint_api.Models.Entities;
using cartint_api.Modules.Employee.DTO;
using cartint_api.Modules.ItemType.DTO;

namespace cartint_api.Modules.ItemType.Features
{
    public class ItemTypeMapper : Profile
    {
        public ItemTypeMapper()
        {
            CreateMap<ItemTypeDTO, item_type>()
              .ForMember(dest => dest.inventory, opt => opt.Ignore());

            CreateMap<ItemTypeDTO, item_type>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
