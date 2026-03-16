using cartint_api.Models.Classes.Responses.Core;
using cartint_api.Models.Entities;
using cartint_api.Modules.PaymentStatus.DTO;
using cartint_api.Modules.PaymentStatus.Features;
using cartint_api.Services.Builders;
using HotChocolate.Types;

namespace cartint_api.Modules.GraphQL.Mutations
{
    public partial class Mutation
    {
        public async Task<Response<payment_status>> CreatePaymentStatusAsync(
            PaymentStatusDTO input,
            [Service] PaymentStatusService _service,
            [Service] ResponseBuilder<payment_status> _builder,
            [Service] PaymentStatusValidator _validator,
            CancellationToken cancellationToken
            )
        {
            var result = await _validator.ValidateAsync(input, cancellationToken);
            if (!result.IsValid)
                return _builder.HandleValidationError(result);
            return await _service.CreateAsync(input, cancellationToken);
        }

        public async Task<Response<payment_status>> UpdatePaymentStatusAsync(
            PaymentStatusDTO input,
            [Service] PaymentStatusService _service,
            [Service] ResponseBuilder<payment_status> _builder,
            [Service] PaymentStatusValidator _validator,
            CancellationToken cancellationToken
            )
        {
            var result = await _validator.ValidateAsync(input, cancellationToken);
            if (!result.IsValid)
                return _builder.HandleValidationError(result);
            return await _service.UpdateAsync(input, cancellationToken);
        }

        public async Task<Response<payment_status>> DeletePaymentStatusAsync(
            Guid guid,
            [Service] PaymentStatusService _service,
            CancellationToken cancellationToken
            )
        {
            return await _service.DeleteAsync(guid, cancellationToken);
        }
    }
}
