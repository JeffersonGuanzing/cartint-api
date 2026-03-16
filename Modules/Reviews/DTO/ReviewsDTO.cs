using NodaTime;

namespace cartint_api.Modules.Reviews.DTO
{
    public record class ReviewsDTO(
        Guid? guid,
        Guid? booking_id,
        Guid? customer_id,
        int? rating,
        string? comment
    );
}
