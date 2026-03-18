using cartint_api.Models.Classes.Responses.Core;
using cartint_api.Models.Entities;
using cartint_api.Modules.VehicleType.DTO;
using cartint_api.Modules.VehicleType.Features;
using cartint_api.Services.Builders;
using HotChocolate.Types;

namespace cartint_api.Modules.GraphQL.Mutations
{
    public partial class Mutation
    {
        public async Task<Response<vehicle_types>> CreateVehicleTypeAsync(
            VehicleTypeDTO input,
            [Service] VehicleTypeService _service,
            [Service] ResponseBuilder<vehicle_types> _builder,
            [Service] VehicleTypeValidator _validator,
            CancellationToken cancellationToken
            )
        {
            var result = await _validator.ValidateAsync(input, cancellationToken);
            if (!result.IsValid)
                return _builder.HandleValidationError(result);
            return await _service.CreateAsync(input, cancellationToken);
        }

        public async Task<Response<vehicle_types>> UpdateVehicleTypeAsync(
            VehicleTypeDTO input,
            [Service] VehicleTypeService _service,
            [Service] ResponseBuilder<vehicle_types> _builder,
            [Service] VehicleTypeValidator _validator,
            CancellationToken cancellationToken
            )
        {
            var result = await _validator.ValidateAsync(input, cancellationToken);
            if (!result.IsValid)
                return _builder.HandleValidationError(result);
            return await _service.UpdateAsync(input, cancellationToken);
        }

        public async Task<Response<vehicle_types>> DeleteVehicleTypeAsync(
            Guid guid,
            [Service] VehicleTypeService _service,
            CancellationToken cancellationToken
            )
        {
            return await _service.DeleteAsync(guid, cancellationToken);
        }
    }
}
