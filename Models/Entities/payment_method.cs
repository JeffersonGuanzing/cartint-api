using System;
using System.Collections.Generic;
using NodaTime;

namespace cartint_api.Models.Entities;

public partial class payment_method
{
    public Guid guid { get; set; }

    public string method { get; set; } = null!;

    public Instant? created_at { get; set; }

    public virtual ICollection<payments> payments { get; set; } = new List<payments>();
}
