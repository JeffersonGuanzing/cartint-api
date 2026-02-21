using NodaTime;

namespace cartint_api.Modules.Status.DTO
{
    public record class StatusDTO(
        Guid? guid,
        string? status1
    );
}
