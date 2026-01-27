using System;
using System.Collections.Generic;
using NodaTime;

namespace cartint_api.Models.Entities;

public partial class role
{
    public Guid guid { get; set; }

    public string name { get; set; } = null!;

    public string? description { get; set; }

    public Instant? created_at { get; set; }

    public virtual ICollection<employees> employees { get; set; } = new List<employees>();
}
