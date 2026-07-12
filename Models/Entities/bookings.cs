using System;
using System.Collections.Generic;
using NodaTime;

namespace cartint_api.Models.Entities;

public partial class bookings
{
    public Guid guid { get; set; }

    public Guid? customer_id { get; set; }

    public Guid? employee_id { get; set; }

    public LocalDate service_date { get; set; }

    public LocalTime service_time { get; set; }

    public Guid? status_id { get; set; }

    public string? service_location { get; set; }

    public decimal? latitude { get; set; }

    public decimal? longitude { get; set; }

    public decimal? total_amount { get; set; }

    public decimal? deposit_amount { get; set; }

    public Guid? payment_status_id { get; set; }

    public string? notes { get; set; }

    public string? cancellation_reason { get; set; }

    public Instant? created_at { get; set; }

    public Instant? updated_at { get; set; }

    public Guid? vehicle_id { get; set; }

    public virtual ICollection<booking_services> booking_services { get; set; } = new List<booking_services>();

    public virtual customers? customer { get; set; }

    public virtual employees? employee { get; set; }

    public virtual ICollection<inventory_usage> inventory_usage { get; set; } = new List<inventory_usage>();

    public virtual payment_status? payment_status { get; set; }

    public virtual ICollection<payments> payments { get; set; } = new List<payments>();

    public virtual ICollection<reviews> reviews { get; set; } = new List<reviews>();

    public virtual status? status { get; set; }

    public virtual vehicles? vehicle { get; set; }
}
