using NodaTime;

namespace cartint_api.Modules.InventoryUsage.DTO
{
    public record class InventoryUsageDTO(
        Guid? guid,
        Guid? booking_id,
        Guid? inventory_id,
        Decimal? quantity_used,
        Instant? usage_date
    );
}
