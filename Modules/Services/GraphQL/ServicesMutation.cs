using cartint_api.Models.Classes.Responses.Core;
using cartint_api.Models.Entities;
using cartint_api.Modules.Services.DTO;
using cartint_api.Modules.Services.Features;
using cartint_api.Services.Builders;
using HotChocolate.Types;

namespace cartint_api.Modules.GraphQL.Mutations
{
    public partial class Mutation
    {
        public async Task<Response<services>> CreateServicesAsync(
            ServicesDTO input,
            [Service] ServicesService _service,
            [Service] ResponseBuilder<services> _builder,
            [Service] ServicesValidator _validator,
            CancellationToken cancellationToken
            )
        {
            var result = await _validator.ValidateAsync(input, cancellationToken);
            if (!result.IsValid)
                return _builder.HandleValidationError(result);
            return await _service.CreateAsync(input, cancellationToken);
        }

        public async Task<Response<services>> UpdateServicesAsync(
            ServicesDTO input,
            [Service] ServicesService _service,
            [Service] ResponseBuilder<services> _builder,
            [Service] ServicesValidator _validator,
            CancellationToken cancellationToken
            )
        {
            var result = await _validator.ValidateAsync(input, cancellationToken);
            if (!result.IsValid)
                return _builder.HandleValidationError(result);
            return await _service.UpdateAsync(input, cancellationToken);
        }

        public async Task<Response<services>> DeleteServicesAsync(
            Guid guid,
            [Service] ServicesService _service,
            CancellationToken cancellationToken
            )
        {
            return await _service.DeleteAsync(guid, cancellationToken);
        }
    }
}
