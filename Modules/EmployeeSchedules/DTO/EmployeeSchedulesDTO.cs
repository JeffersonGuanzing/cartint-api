using NodaTime;

namespace cartint_api.Modules.EmployeeSchedules.DTO
{
    public record class EmployeeSchedulesDTO(
        Guid? guid,
        Guid? employee_id,
        LocalDate? work_date,
        LocalTime? start_time,
        LocalTime? end_time,
        bool? is_available,
        string? notes,
        Instant? created_at
    );
}
