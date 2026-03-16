using NodaTime;

namespace cartint_api.Modules.PaymentStatus.DTO
{
    public record class PaymentStatusDTO(
        Guid? guid,
        string? status
    );
}
