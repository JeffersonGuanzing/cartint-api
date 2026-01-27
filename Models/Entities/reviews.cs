using System;
using System.Collections.Generic;
using NodaTime;

namespace cartint_api.Models.Entities;

public partial class reviews
{
    public Guid guid { get; set; }

    public Guid? booking_id { get; set; }

    public Guid? customer_id { get; set; }

    public int rating { get; set; }

    public string? comment { get; set; }

    public Instant? created_at { get; set; }

    public virtual bookings? booking { get; set; }

    public virtual customers? customer { get; set; }
}
