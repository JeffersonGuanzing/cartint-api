using System;
using System.Collections.Generic;
using NodaTime;

namespace cartint_api.Models.Entities;

public partial class inventory_usage
{
    public Guid guid { get; set; }

    public Guid? booking_id { get; set; }

    public Guid? inventory_id { get; set; }

    public decimal quantity_used { get; set; }

    public Instant? usage_date { get; set; }

    public virtual bookings? booking { get; set; }

    public virtual inventory? inventory { get; set; }
}
