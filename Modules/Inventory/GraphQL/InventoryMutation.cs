using cartint_api.Models.Classes.Responses.Core;
using cartint_api.Models.Entities;
using cartint_api.Modules.Inventory.DTO;
using cartint_api.Modules.Inventory.Features;
using cartint_api.Services.Builders;
using HotChocolate.Types;

namespace cartint_api.Modules.GraphQL.Mutations
{
    public partial class Mutation
    {
        public async Task<Response<inventory>> CreateInventoryAsync(
            InventoryDTO input,
            [Service] InventoryService _service,
            [Service] ResponseBuilder<inventory> _builder,
            [Service] InventoryValidator _validator,
            CancellationToken cancellationToken
            )
        {
            var result = await _validator.ValidateAsync(input, cancellationToken);
            if (!result.IsValid)
                return _builder.HandleValidationError(result);
            return await _service.CreateAsync(input, cancellationToken);
        }

        public async Task<Response<inventory>> UpdateInventoryAsync(
            InventoryDTO input,
            [Service] InventoryService _service,
            [Service] ResponseBuilder<inventory> _builder,
            [Service] InventoryValidator _validator,
            CancellationToken cancellationToken
            )
        {
            var result = await _validator.ValidateAsync(input, cancellationToken);
            if (!result.IsValid)
                return _builder.HandleValidationError(result);
            return await _service.UpdateAsync(input, cancellationToken);
        }

        public async Task<Response<inventory>> DeleteInventoryAsync(
            Guid guid,
            [Service] InventoryService _service,
            CancellationToken cancellationToken
            )
        {
            return await _service.DeleteAsync(guid, cancellationToken);
        }
    }
}
