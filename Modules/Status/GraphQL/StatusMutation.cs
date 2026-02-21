using cartint_api.Models.Classes.Responses.Core;
using cartint_api.Models.Entities;
using cartint_api.Modules.Status.DTO;
using cartint_api.Modules.Status.Features;
using cartint_api.Services.Builders;
using HotChocolate.Types;

namespace cartint_api.Modules.GraphQL.Mutations
{
    public partial class Mutation
    {
        public async Task<Response<status>> CreateStatusAsync(
            StatusDTO input,
            [Service] StatusService _service,
            [Service] ResponseBuilder<status> _builder,
            [Service] StatusValidator _validator,
            CancellationToken cancellationToken
            )
        {
            var result = await _validator.ValidateAsync(input, cancellationToken);
            if (!result.IsValid)
                return _builder.HandleValidationError(result);
            return await _service.CreateAsync(input, cancellationToken);
        }

        public async Task<Response<status>> UpdateStatusAsync(
            StatusDTO input,
            [Service] StatusService _service,
            [Service] ResponseBuilder<status> _builder,
            [Service] StatusValidator _validator,
            CancellationToken cancellationToken
            )
        {
            var result = await _validator.ValidateAsync(input, cancellationToken);
            if (!result.IsValid)
                return _builder.HandleValidationError(result);
            return await _service.UpdateAsync(input, cancellationToken);
        }

        public async Task<Response<status>> DeleteStatusAsync(
            Guid guid,
            [Service] StatusService _service,
            CancellationToken cancellationToken
            )
        {
            return await _service.DeleteAsync(guid, cancellationToken);
        }
    }
}
