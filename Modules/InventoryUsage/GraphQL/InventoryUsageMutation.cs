using cartint_api.Models.Classes.Responses.Core;
using cartint_api.Models.Entities;
using cartint_api.Modules.InventoryUsage.DTO;
using cartint_api.Modules.InventoryUsage.Features;
using cartint_api.Services.Builders;
using HotChocolate.Types;

namespace cartint_api.Modules.GraphQL.Mutations
{
    public partial class Mutation
    {
        public async Task<Response<inventory_usage>> CreateInventoryUsageAsync(
            InventoryUsageDTO input,
            [Service] InventoryUsageService _service,
            [Service] ResponseBuilder<inventory_usage> _builder,
            [Service] InventoryUsageValidator _validator,
            CancellationToken cancellationToken
            )
        {
            var result = await _validator.ValidateAsync(input, cancellationToken);
            if (!result.IsValid)
                return _builder.HandleValidationError(result);
            return await _service.CreateAsync(input, cancellationToken);
        }

        public async Task<Response<inventory_usage>> UpdateInventoryUsageAsync(
            InventoryUsageDTO input,
            [Service] InventoryUsageService _service,
            [Service] ResponseBuilder<inventory_usage> _builder,
            [Service] InventoryUsageValidator _validator,
            CancellationToken cancellationToken
            )
        {
            var result = await _validator.ValidateAsync(input, cancellationToken);
            if (!result.IsValid)
                return _builder.HandleValidationError(result);
            return await _service.UpdateAsync(input, cancellationToken);
        }

        public async Task<Response<inventory_usage>> DeleteInventoryUsageAsync(
            Guid guid,
            [Service] InventoryUsageService _service,
            CancellationToken cancellationToken
            )
        {
            return await _service.DeleteAsync(guid, cancellationToken);
        }
    }
}
