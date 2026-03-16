using cartint_api.Models.Classes.Responses.Core;
using cartint_api.Models.Entities;
using cartint_api.Modules.Payments.DTO;
using cartint_api.Modules.Payments.Features;
using cartint_api.Services.Builders;
using HotChocolate.Types;

namespace cartint_api.Modules.GraphQL.Mutations
{
    public partial class Mutation
    {
        public async Task<Response<payments>> CreatePaymentsAsync(
            PaymentsDTO input,
            [Service] PaymentsService _service,
            [Service] ResponseBuilder<payments> _builder,
            [Service] PaymentsValidator _validator,
            CancellationToken cancellationToken
            )
        {
            var result = await _validator.ValidateAsync(input, cancellationToken);
            if (!result.IsValid)
                return _builder.HandleValidationError(result);
            return await _service.CreateAsync(input, cancellationToken);
        }

        public async Task<Response<payments>> UpdatePaymentsAsync(
            PaymentsDTO input,
            [Service] PaymentsService _service,
            [Service] ResponseBuilder<payments> _builder,
            [Service] PaymentsValidator _validator,
            CancellationToken cancellationToken
            )
        {
            var result = await _validator.ValidateAsync(input, cancellationToken);
            if (!result.IsValid)
                return _builder.HandleValidationError(result);
            return await _service.UpdateAsync(input, cancellationToken);
        }

        public async Task<Response<payments>> DeletePaymentsAsync(
            Guid guid,
            [Service] PaymentsService _service,
            CancellationToken cancellationToken
            )
        {
            return await _service.DeleteAsync(guid, cancellationToken);
        }
    }
}
