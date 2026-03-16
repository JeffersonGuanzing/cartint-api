using AutoMapper;
using cartint_api.Models.Entities;
using cartint_api.Modules.Employee.DTO;
using cartint_api.Modules.PaymentMethod.DTO;

namespace cartint_api.Modules.PaymentMethod.Features
{
    public class PaymentMethodMapper : Profile
    {
        public PaymentMethodMapper()
        {
            CreateMap<PaymentMethodDTO, payment_method>()
               .ForMember(dest => dest.payments, opt => opt.Ignore());

            CreateMap<PaymentMethodDTO, payment_method>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
