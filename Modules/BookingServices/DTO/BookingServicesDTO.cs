using NodaTime;

namespace cartint_api.Modules.BookingServices.DTO
{
    public record class BookingServicesDTO(
        Guid? guid,
        Guid? booking_id,
        Guid? service_id,
        Guid? vehicle_type_id,
        int? quantity,
        decimal? unit_price,
        decimal? subtotal,
        Instant? created_at
    );
}
