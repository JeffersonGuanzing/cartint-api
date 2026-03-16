using NodaTime;

namespace cartint_api.Modules.Payments.DTO
{
    public record class PaymentsDTO(
        Guid? guid,
        Guid? booking_id,
        decimal? amount,
        Guid? payment_method_id,
        Guid? payment_type_id,
        string? transaction_reference,
        string? notes
    );
}
