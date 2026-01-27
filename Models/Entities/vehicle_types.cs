using System;
using System.Collections.Generic;
using NodaTime;

namespace cartint_api.Models.Entities;

public partial class vehicle_types
{
    public Guid guid { get; set; }

    public string type_name { get; set; } = null!;

    public decimal? price_multiplier { get; set; }

    public Instant? created_at { get; set; }

    public virtual ICollection<booking_services> booking_services { get; set; } = new List<booking_services>();

    public virtual ICollection<vehicles> vehicles { get; set; } = new List<vehicles>();
}
