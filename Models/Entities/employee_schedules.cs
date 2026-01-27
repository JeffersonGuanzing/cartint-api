using System;
using System.Collections.Generic;
using NodaTime;

namespace cartint_api.Models.Entities;

public partial class employee_schedules
{
    public Guid guid { get; set; }

    public Guid? employee_id { get; set; }

    public LocalDate work_date { get; set; }

    public LocalTime start_time { get; set; }

    public LocalTime end_time { get; set; }

    public bool? is_available { get; set; }

    public string? notes { get; set; }

    public Instant? created_at { get; set; }

    public virtual employees? employee { get; set; }
}
