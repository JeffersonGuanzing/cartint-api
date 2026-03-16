using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Repositories;

namespace cartint_api.Modules.Reviews.Features
{
    public class ReviewsRepository(CarTintContext context): BaseRepository<reviews>(context)
    {
    }
}
