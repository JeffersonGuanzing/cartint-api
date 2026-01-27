using System;
using System.Collections.Generic;
using NodaTime;

namespace cartint_api.Models.Entities;

public partial class employees
{
    public Guid guid { get; set; }

    public string first_name { get; set; } = null!;

    public string last_name { get; set; } = null!;

    public string email { get; set; } = null!;

    public string phone { get; set; } = null!;

    public Guid? role_id { get; set; }

    public LocalDate hire_date { get; set; }

    public bool? is_active { get; set; }

    public decimal? hourly_rate { get; set; }

    public Instant? created_at { get; set; }

    public Instant? updated_at { get; set; }

    public virtual ICollection<bookings> bookings { get; set; } = new List<bookings>();

    public virtual ICollection<employee_schedules> employee_schedules { get; set; } = new List<employee_schedules>();

    public virtual role? role { get; set; }
}
