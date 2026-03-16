using NodaTime;

namespace cartint_api.Modules.Inventory.DTO
{
    public record class InventoryDTO(
        Guid? guid,
        string? item_name,
        string? description,
        Guid? item_type_id,
        decimal? quantity_in_stock,
        string? unit_of_measure,
        decimal? reorder_level, 
        decimal? unit_cost, 
        string? supplier,
        LocalDate? last_restocked,
        Instant? created_at
    );
}
