using NodaTime;

namespace cartint_api.Modules.PaymentMethod.DTO
{
    public record class PaymentMethodDTO(
        Guid? guid,
        string? method
    );
}
