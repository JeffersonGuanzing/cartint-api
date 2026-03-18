using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Repositories;

namespace cartint_api.Modules.Services.Features
{
    public class ServicesRepository(CarTintContext context): BaseRepository<services>(context)
    {
    }
}
