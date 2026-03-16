using NodaTime;

namespace cartint_api.Modules.PaymentType.DTO
{
    public record class PaymentTypeDTO(
        Guid? guid,
        string? type
    );
}
