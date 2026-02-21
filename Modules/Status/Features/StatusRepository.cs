using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Repositories;

namespace cartint_api.Modules.Status.Features
{
    public class StatusRepository(CarTintContext context): BaseRepository<status>(context)
    {
    }
}
