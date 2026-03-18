using cartint_api.Models.Classes.Responses.Core;
using cartint_api.Models.Entities;
using cartint_api.Modules.Vehicle.DTO;
using cartint_api.Modules.Vehicle.Features;
using cartint_api.Services.Builders;
using HotChocolate.Types;

namespace cartint_api.Modules.GraphQL.Mutations
{
    public partial class Mutation
    {
        public async Task<Response<vehicles>> CreateVehicleAsync(
            VehicleDTO input,
            [Service] VehicleService _service,
            [Service] ResponseBuilder<vehicles> _builder,
            [Service] VehicleValidator _validator,
            CancellationToken cancellationToken
            )
        {
            var result = await _validator.ValidateAsync(input, cancellationToken);
            if (!result.IsValid)
                return _builder.HandleValidationError(result);
            return await _service.CreateAsync(input, cancellationToken);
        }

        public async Task<Response<vehicles>> UpdateVehicleAsync(
            VehicleDTO input,
            [Service] VehicleService _service,
            [Service] ResponseBuilder<vehicles> _builder,
            [Service] VehicleValidator _validator,
            CancellationToken cancellationToken
            )
        {
            var result = await _validator.ValidateAsync(input, cancellationToken);
            if (!result.IsValid)
                return _builder.HandleValidationError(result);
            return await _service.UpdateAsync(input, cancellationToken);
        }

        public async Task<Response<vehicles>> DeleteVehicleAsync(
            Guid guid,
            [Service] VehicleService _service,
            CancellationToken cancellationToken
            )
        {
            return await _service.DeleteAsync(guid, cancellationToken);
        }
    }
}
