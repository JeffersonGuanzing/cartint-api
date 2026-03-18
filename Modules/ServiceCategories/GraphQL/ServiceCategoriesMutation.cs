using cartint_api.Models.Classes.Responses.Core;
using cartint_api.Models.Entities;
using cartint_api.Modules.ServiceCategories.DTO;
using cartint_api.Modules.ServiceCategories.Features;
using cartint_api.Services.Builders;
using HotChocolate.Types;

namespace cartint_api.Modules.GraphQL.Mutations
{
    public partial class Mutation
    {
        public async Task<Response<service_categories>> CreateServiceCategoriesAsync(
            ServiceCategoriesDTO input,
            [Service] ServiceCategoriesService _service,
            [Service] ResponseBuilder<service_categories> _builder,
            [Service] ServiceCategoriesValidator _validator,
            CancellationToken cancellationToken
            )
        {
            var result = await _validator.ValidateAsync(input, cancellationToken);
            if (!result.IsValid)
                return _builder.HandleValidationError(result);
            return await _service.CreateAsync(input, cancellationToken);
        }

        public async Task<Response<service_categories>> UpdateServiceCategoriesAsync(
            ServiceCategoriesDTO input,
            [Service] ServiceCategoriesService _service,
            [Service] ResponseBuilder<service_categories> _builder,
            [Service] ServiceCategoriesValidator _validator,
            CancellationToken cancellationToken
            )
        {
            var result = await _validator.ValidateAsync(input, cancellationToken);
            if (!result.IsValid)
                return _builder.HandleValidationError(result);
            return await _service.UpdateAsync(input, cancellationToken);
        }

        public async Task<Response<service_categories>> DeleteServiceCategoriesAsync(
            Guid guid,
            [Service] ServiceCategoriesService _service,
            CancellationToken cancellationToken
            )
        {
            return await _service.DeleteAsync(guid, cancellationToken);
        }
    }
}
