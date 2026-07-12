using NodaTime;

namespace cartint_api.Modules.Booking.DTO
{
    public record class BookingDTO(
        Guid? guid,
        Guid? customer_id,
        Guid? employee_id,
        Guid? vehicle_id,
        LocalDate? service_date,
        LocalTime? service_time, 
        Guid? status_id, 
        string? service_location,
        decimal? latitude, 
        decimal longitude,
        decimal? total_amount,
        decimal? deposit_amount, 
        Guid? payment_status_id, 
        string? notes, 
        string? cancellation_reason
    );
}
