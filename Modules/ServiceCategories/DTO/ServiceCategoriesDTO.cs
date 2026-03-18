using NodaTime;

namespace cartint_api.Modules.ServiceCategories.DTO
{
    public record class ServiceCategoriesDTO(
        Guid? guid,
        string? name,
        string? description,
        Instant? created_at
    );
}
