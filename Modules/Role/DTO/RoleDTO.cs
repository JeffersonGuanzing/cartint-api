using NodaTime;

namespace cartint_api.Modules.Role.DTO
{
    public record class RoleDTO(
        Guid? guid,
        string? name,
        string? description,
        Instant? created_at
    );
}
