using cartint_api.Models.Classes.Responses.Core;
using cartint_api.Models.Entities;
using cartint_api.Modules.PaymentType.DTO;
using cartint_api.Modules.PaymentType.Features;
using cartint_api.Services.Builders;
using HotChocolate.Types;

namespace cartint_api.Modules.GraphQL.Mutations
{
    public partial class Mutation
    {
        public async Task<Response<payment_type>> CreatePaymentTypeAsync(
            PaymentTypeDTO input,
            [Service] PaymentTypeService _service,
            [Service] ResponseBuilder<payment_type> _builder,
            [Service] PaymentTypeValidator _validator,
            CancellationToken cancellationToken
            )
        {
            var result = await _validator.ValidateAsync(input, cancellationToken);
            if (!result.IsValid)
                return _builder.HandleValidationError(result);
            return await _service.CreateAsync(input, cancellationToken);
        }

        public async Task<Response<payment_type>> UpdatePaymentTypeAsync(
            PaymentTypeDTO input,
            [Service] PaymentTypeService _service,
            [Service] ResponseBuilder<payment_type> _builder,
            [Service] PaymentTypeValidator _validator,
            CancellationToken cancellationToken
            )
        {
            var result = await _validator.ValidateAsync(input, cancellationToken);
            if (!result.IsValid)
                return _builder.HandleValidationError(result);
            return await _service.UpdateAsync(input, cancellationToken);
        }

        public async Task<Response<payment_type>> DeletePaymentTypeAsync(
            Guid guid,
            [Service] PaymentTypeService _service,
            CancellationToken cancellationToken
            )
        {
            return await _service.DeleteAsync(guid, cancellationToken);
        }
    }
}
