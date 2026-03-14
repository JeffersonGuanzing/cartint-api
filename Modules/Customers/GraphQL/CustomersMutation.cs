using cartint_api.Models.Classes.Responses.Core;
using cartint_api.Models.Entities;
using cartint_api.Modules.Customers.DTO;
using cartint_api.Modules.Customers.Features;
using cartint_api.Services.Builders;
using HotChocolate.Types;

namespace cartint_api.Modules.GraphQL.Mutations
{
    public partial class Mutation
    {
        public async Task<Response<customers>> CreateCustomersAsync(
            CustomersDTO input,
            [Service] CustomersService _service,
            [Service] ResponseBuilder<customers> _builder,
            [Service] CustomersValidator _validator,
            CancellationToken cancellationToken
            )
        {
            var result = await _validator.ValidateAsync(input, cancellationToken);
            if (!result.IsValid)
                return _builder.HandleValidationError(result);
            return await _service.CreateAsync(input, cancellationToken);
        }

        public async Task<Response<customers>> UpdateCustomersAsync(
            CustomersDTO input,
            [Service] CustomersService _service,
            [Service] ResponseBuilder<customers> _builder,
            [Service] CustomersValidator _validator,
            CancellationToken cancellationToken
            )
        {
            var result = await _validator.ValidateAsync(input, cancellationToken);
            if (!result.IsValid)
                return _builder.HandleValidationError(result);
            return await _service.UpdateAsync(input, cancellationToken);
        }

        public async Task<Response<customers>> DeleteCustomersAsync(
            Guid guid,
            [Service] CustomersService _service,
            CancellationToken cancellationToken
            )
        {
            return await _service.DeleteAsync(guid, cancellationToken);
        }
    }
}
