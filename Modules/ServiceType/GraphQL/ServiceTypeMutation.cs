using cartint_api.Models.Classes.Responses.Core;
using cartint_api.Models.Entities;
using cartint_api.Modules.ServiceType.DTO;
using cartint_api.Modules.ServiceType.Features;
using cartint_api.Services.Builders;
using HotChocolate.Types;

namespace cartint_api.Modules.GraphQL.Mutations
{
    public partial class Mutation
    {
        public async Task<Response<service_type>> CreateServiceTypeAsync(
            ServiceTypeDTO input,
            [Service] ServiceTypeService _service,
            [Service] ResponseBuilder<service_type> _builder,
            [Service] ServiceTypeValidator _validator,
            CancellationToken cancellationToken
            )
        {
            var result = await _validator.ValidateAsync(input, cancellationToken);
            if (!result.IsValid)
                return _builder.HandleValidationError(result);
            return await _service.CreateAsync(input, cancellationToken);
        }

        public async Task<Response<service_type>> UpdateServiceTypeAsync(
            ServiceTypeDTO input,
            [Service] ServiceTypeService _service,
            [Service] ResponseBuilder<service_type> _builder,
            [Service] ServiceTypeValidator _validator,
            CancellationToken cancellationToken
            )
        {
            var result = await _validator.ValidateAsync(input, cancellationToken);
            if (!result.IsValid)
                return _builder.HandleValidationError(result);
            return await _service.UpdateAsync(input, cancellationToken);
        }

        public async Task<Response<service_type>> DeleteServiceTypeAsync(
            Guid guid,
            [Service] ServiceTypeService _service,
            CancellationToken cancellationToken
            )
        {
            return await _service.DeleteAsync(guid, cancellationToken);
        }
    }
}
