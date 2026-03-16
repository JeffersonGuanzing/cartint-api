using cartint_api.Models.Classes.Responses.Core;
using cartint_api.Models.Entities;
using cartint_api.Modules.ItemType.DTO;
using cartint_api.Modules.ItemType.Features;
using cartint_api.Services.Builders;
using HotChocolate.Types;

namespace cartint_api.Modules.GraphQL.Mutations
{
    public partial class Mutation
    {
        public async Task<Response<item_type>> CreateItemTypeAsync(
            ItemTypeDTO input,
            [Service] ItemTypeService _service,
            [Service] ResponseBuilder<item_type> _builder,
            [Service] ItemTypeValidator _validator,
            CancellationToken cancellationToken
            )
        {
            var result = await _validator.ValidateAsync(input, cancellationToken);
            if (!result.IsValid)
                return _builder.HandleValidationError(result);
            return await _service.CreateAsync(input, cancellationToken);
        }

        public async Task<Response<item_type>> UpdateItemTypeAsync(
            ItemTypeDTO input,
            [Service] ItemTypeService _service,
            [Service] ResponseBuilder<item_type> _builder,
            [Service] ItemTypeValidator _validator,
            CancellationToken cancellationToken
            )
        {
            var result = await _validator.ValidateAsync(input, cancellationToken);
            if (!result.IsValid)
                return _builder.HandleValidationError(result);
            return await _service.UpdateAsync(input, cancellationToken);
        }

        public async Task<Response<item_type>> DeleteItemTypeAsync(
            Guid guid,
            [Service] ItemTypeService _service,
            CancellationToken cancellationToken
            )
        {
            return await _service.DeleteAsync(guid, cancellationToken);
        }
    }
}
