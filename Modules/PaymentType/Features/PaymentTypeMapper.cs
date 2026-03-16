using AutoMapper;
using cartint_api.Models.Entities;
using cartint_api.Modules.PaymentMethod.DTO;
using cartint_api.Modules.PaymentType.DTO;

namespace cartint_api.Modules.PaymentType.Features
{
    public class PaymentTypeMapper : Profile
    {
        public PaymentTypeMapper()
        {
            CreateMap<PaymentTypeDTO, payment_type>()
              .ForMember(dest => dest.payments, opt => opt.Ignore());

            CreateMap<PaymentTypeDTO, payment_type>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
