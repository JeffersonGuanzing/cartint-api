using NodaTime;

namespace cartint_api.Modules.Customers.DTO
{
    public record class CustomersDTO(
        Guid? guid,
        string? first_name,
        string? last_name,
        string? email,
        string? phone,
        string? address,
        string? city,
        string? postal_code,
        Instant? created_at
    );
}
