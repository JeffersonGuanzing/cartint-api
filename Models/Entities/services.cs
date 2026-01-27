using System;
using System.Collections.Generic;
using NodaTime;

namespace cartint_api.Models.Entities;

public partial class services
{
    public Guid guid { get; set; }

    public Guid? category_id { get; set; }

    public string name { get; set; } = null!;

    public string? description { get; set; }

    public Guid? service_type_id { get; set; }

    public decimal base_price { get; set; }

    public int estimated_duration { get; set; }

    public bool? _active { get; set; }

    public bool? _deleted { get; set; }

    public Instant? created_at { get; set; }

    public Instant? updated_at { get; set; }

    public virtual ICollection<booking_services> booking_services { get; set; } = new List<booking_services>();

    public virtual service_categories? category { get; set; }

    public virtual service_type? service_type { get; set; }
}
