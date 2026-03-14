using cartint_api.Models.Classes.Responses.Core;
using cartint_api.Models.Entities;
using cartint_api.Modules.BookingServices.DTO;
using cartint_api.Services.Builders;
using cartint_api.Modules.Features;

namespace cartint_api.Modules.GraphQL.Mutations
{
    public partial class Mutation
    {
        public async Task<Response<booking_services>> CreateBookingServicesAsync(
            BookingServicesDTO input,
            [Service] BookingServicesService _service,
            [Service] ResponseBuilder<booking_services> _builder,
            [Service] BookingServicesValidator _validator,
            CancellationToken cancellationToken
            )
        {
            var result = await _validator.ValidateAsync(input, cancellationToken);
            if (!result.IsValid)
                return _builder.HandleValidationError(result);
            return await _service.CreateAsync(input, cancellationToken);
        }

        public async Task<Response<booking_services>> UpdateBookingServicesAsync(
            BookingServicesDTO input,
            [Service] BookingServicesService _service,
            [Service] ResponseBuilder<booking_services> _builder,
            [Service] BookingServicesValidator _validator,
            CancellationToken cancellationToken
            )
        {
            var result = await _validator.ValidateAsync(input, cancellationToken);
            if (!result.IsValid)
                return _builder.HandleValidationError(result);
            return await _service.UpdateAsync(input, cancellationToken);
        }

        public async Task<Response<booking_services>> DeleteBookingServicesAsync(
            Guid guid,
            [Service] BookingServicesService _service,
            CancellationToken cancellationToken
            )
        {
            return await _service.DeleteAsync(guid, cancellationToken);
        }
    }
}
