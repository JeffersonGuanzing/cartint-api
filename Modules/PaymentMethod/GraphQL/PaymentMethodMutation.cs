using cartint_api.Models.Classes.Responses.Core;
using cartint_api.Models.Entities;
using cartint_api.Modules.PaymentMethod.DTO;
using cartint_api.Modules.PaymentMethod.Features;
using cartint_api.Services.Builders;
using HotChocolate.Types;

namespace cartint_api.Modules.GraphQL.Mutations
{
    public partial class Mutation
    {
        public async Task<Response<payment_method>> CreatePaymentMethodAsync(
            PaymentMethodDTO input,
            [Service] PaymentMethodService _service,
            [Service] ResponseBuilder<payment_method> _builder,
            [Service] PaymentMethodValidator _validator,
            CancellationToken cancellationToken
            )
        {
            var result = await _validator.ValidateAsync(input, cancellationToken);
            if (!result.IsValid)
                return _builder.HandleValidationError(result);
            return await _service.CreateAsync(input, cancellationToken);
        }

        public async Task<Response<payment_method>> UpdatePaymentMethodAsync(
            PaymentMethodDTO input,
            [Service] PaymentMethodService _service,
            [Service] ResponseBuilder<payment_method> _builder,
            [Service] PaymentMethodValidator _validator,
            CancellationToken cancellationToken
            )
        {
            var result = await _validator.ValidateAsync(input, cancellationToken);
            if (!result.IsValid)
                return _builder.HandleValidationError(result);
            return await _service.UpdateAsync(input, cancellationToken);
        }

        public async Task<Response<payment_method>> DeletePaymentMethodAsync(
            Guid guid,
            [Service] PaymentMethodService _service,
            CancellationToken cancellationToken
            )
        {
            return await _service.DeleteAsync(guid, cancellationToken);
        }
    }
}
