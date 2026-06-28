using NodaTime;

namespace cartint_api.Modules.Employee.DTO
{
    public record class EmployeeDTO(
        Guid? guid,
        string? first_name,
        string? last_name,
        string? email,
        string? phone,
        Guid? role_id,
        LocalDate? hire_date,
        decimal? hourly_rate
    );
}
