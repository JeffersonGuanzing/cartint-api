using System;
using System.Collections.Generic;
using NodaTime;

namespace cartint_api.Models.Entities;

public partial class vehicles
{
    public Guid guid { get; set; }

    public Guid? customer_id { get; set; }

    public Guid? vehicle_type_id { get; set; }

    public string? make { get; set; }

    public string? model { get; set; }

    public int? year { get; set; }

    public string? color { get; set; }

    public string? license_plate { get; set; }

    public Instant? created_at { get; set; }

    public Instant? updated_at { get; set; }

    public virtual ICollection<bookings>? bookings { get; set; } = new List<bookings>();

    public virtual customers? customer { get; set; }

    public virtual vehicle_types? vehicle_type { get; set; }
}
