using cartint_api.Models.Classes.Responses.Core;
using cartint_api.Models.Entities;
using cartint_api.Modules.Booking.DTO;
using cartint_api.Modules.Booking.Features;
using cartint_api.Services.Builders;

namespace cartint_api.Modules.GraphQL.Mutations
{
    public partial class Mutation
    {
        public async Task<Response<bookings>> CreateBookingAsync(
            BookingDTO input,
            [Service] BookingService _service,
            [Service] ResponseBuilder<bookings> _builder,
            [Service] BookingValidator _validator,
            CancellationToken cancellationToken
            )
        {
            var result = await _validator.ValidateAsync(input, cancellationToken);
            if (!result.IsValid)
                return _builder.HandleValidationError(result);
            return await _service.CreateAsync(input, cancellationToken);
        }

        public async Task<Response<bookings>> UpdateBookingAsync(
            BookingDTO input,
            [Service] BookingService _service,
            [Service] ResponseBuilder<bookings> _builder,
            [Service] BookingValidator _validator,
            CancellationToken cancellationToken
            )
        {
            var result = await _validator.ValidateAsync(input, cancellationToken);
            if (!result.IsValid)
                return _builder.HandleValidationError(result);
            return await _service.UpdateAsync(input, cancellationToken);
        }
            
        public async Task<Response<bookings>> DeleteBookingAsync(
            Guid guid,
            [Service] BookingService _service,
            CancellationToken cancellationToken
            )
        {
            return await _service.DeleteAsync(guid, cancellationToken);
        }
    }
}
