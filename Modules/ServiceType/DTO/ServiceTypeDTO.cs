using NodaTime;

namespace cartint_api.Modules.ServiceType.DTO
{
    public record class ServiceTypeDTO(
        Guid? guid,
        string? name,
        string? description,
        Instant? created_at
    );
}
