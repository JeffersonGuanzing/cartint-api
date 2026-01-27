using System;
using System.Collections.Generic;
using NodaTime;

namespace cartint_api.Models.Entities;

public partial class payments
{
    public Guid guid { get; set; }

    public Guid? booking_id { get; set; }

    public decimal amount { get; set; }

    public Guid? payment_method_id { get; set; }

    public Guid? payment_type_id { get; set; }

    public string? transaction_reference { get; set; }

    public Instant? payment_date { get; set; }

    public string? notes { get; set; }

    public virtual bookings? booking { get; set; }

    public virtual payment_method? payment_method { get; set; }

    public virtual payment_type? payment_type { get; set; }
}
