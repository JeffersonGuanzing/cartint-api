using NodaTime;

namespace cartint_api.Modules.ItemType.DTO
{
    public record class ItemTypeDTO(
        Guid? guid,
        string? type
    );
}
