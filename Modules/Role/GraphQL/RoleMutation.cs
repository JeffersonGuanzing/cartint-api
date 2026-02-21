using cartint_api.Models.Classes.Responses.Core;
using cartint_api.Models.Entities;
using cartint_api.Modules.Role.DTO;
using cartint_api.Modules.Role.Features;
using cartint_api.Services.Builders;
using HotChocolate.Types;

namespace cartint_api.Modules.GraphQL.Mutations
{
    public partial class Mutation
    {
        public async Task<Response<role>> CreateRoleAsync(
            RoleDTO input,
            [Service] RoleService _service,
            [Service] ResponseBuilder<role> _builder,
            [Service] RoleValidator _validator,
            CancellationToken cancellationToken
            )
        {
            var result = await _validator.ValidateAsync(
                    input,
                    cancellationToken);
            if (!result.IsValid)
                return _builder.HandleValidationError(result);

            return await _service.CreateAsync(input, cancellationToken);
        }

        public async Task<Response<role>> UpdateBinTypeAsync(
            RoleDTO input,
            [Service] RoleService _service,
            [Service] ResponseBuilder<role> _builder,
            [Service] RoleValidator _validator,
            CancellationToken cancellationToken
            )
        {
            var result = await _validator.ValidateAsync(input, cancellationToken);
            if (!result.IsValid)
                return _builder.HandleValidationError(result);

            return await _service.UpdateAsync(input, cancellationToken);
        }

        public async Task<Response<role>> DeleteBinTypeAsync(
            Guid guid,
            [Service] RoleService _service,
            CancellationToken cancellationToken
            )
        {
            return await _service.DeleteAsync(guid, cancellationToken);
        }
    }
}
