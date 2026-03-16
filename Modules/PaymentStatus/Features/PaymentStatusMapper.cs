using AutoMapper;
using cartint_api.Models.Entities;
using cartint_api.Modules.PaymentStatus.DTO;

namespace cartint_api.Modules.PaymentStatus.Features
{
    public class PaymentStatusMapper : Profile
    {
        public PaymentStatusMapper()
        {
            CreateMap<PaymentStatusDTO, payment_status>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
