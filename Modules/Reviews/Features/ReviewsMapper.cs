using AutoMapper;
using cartint_api.Models.Entities;
using cartint_api.Modules.Reviews.DTO;

namespace cartint_api.Modules.Reviews.Features
{
    public class ReviewsMapper : Profile
    {
        public ReviewsMapper()
        {
            CreateMap<ReviewsDTO, reviews>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
