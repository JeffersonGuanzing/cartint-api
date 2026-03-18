using NodaTime;

namespace cartint_api.Modules.Services.DTO
{
    public record class ServicesDTO(
        Guid? guid,
        Guid? category_id,
        string? name,
        string? description,
        Guid? service_type_id,
        decimal? base_price,
        int? estimated_duration
    );
}
