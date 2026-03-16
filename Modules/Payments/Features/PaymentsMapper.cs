using AutoMapper;
using cartint_api.Models.Entities;
using cartint_api.Modules.Payments.DTO;

namespace cartint_api.Modules.Payments.Features
{
    public class PaymentsMapper : Profile
    {
        public PaymentsMapper()
        {
            CreateMap<PaymentsDTO, payments>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
