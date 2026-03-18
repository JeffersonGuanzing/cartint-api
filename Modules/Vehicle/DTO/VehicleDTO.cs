using NodaTime;

namespace cartint_api.Modules.Vehicle.DTO
{
    public record class VehicleDTO(
        Guid? guid,
        Guid? customer_id,
        Guid? vehicle_type_id,
        string? make,
        string? model,
        int? year,
        string? color,
        string? license_plate
    );
}
