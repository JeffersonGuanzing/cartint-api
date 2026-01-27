using System;
using System.Collections.Generic;
using NodaTime;

namespace cartint_api.Models.Entities;

public partial class booking_services
{
    public Guid guid { get; set; }

    public Guid? booking_id { get; set; }

    public Guid? service_id { get; set; }

    public Guid? vehicle_type_id { get; set; }

    public int? quantity { get; set; }

    public decimal unit_price { get; set; }

    public decimal subtotal { get; set; }

    public Instant? created_at { get; set; }

    public virtual bookings? booking { get; set; }

    public virtual services? service { get; set; }

    public virtual vehicle_types? vehicle_type { get; set; }
}
