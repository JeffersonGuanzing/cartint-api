using NodaTime;

namespace cartint_api.Modules.VehicleType.DTO
{
    public record class VehicleTypeDTO(
        Guid? guid,
        string? type_name,
        decimal? price_multiplier
    );
}
