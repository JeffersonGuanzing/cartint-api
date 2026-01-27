using System;
using System.Collections.Generic;
using NodaTime;

namespace cartint_api.Models.Entities;

public partial class service_categories
{
    public Guid guid { get; set; }

    public string name { get; set; } = null!;

    public string? description { get; set; }

    public Instant? created_at { get; set; }

    public bool? _active { get; set; }

    public bool? _deleted { get; set; }

    public virtual ICollection<services> services { get; set; } = new List<services>();
}
