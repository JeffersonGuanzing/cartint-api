using System;
using System.Collections.Generic;
using NodaTime;

namespace cartint_api.Models.Entities;

public partial class item_type
{
    public Guid guid { get; set; }

    public string type { get; set; } = null!;

    public Instant? created_at { get; set; }

    public virtual ICollection<inventory> inventory { get; set; } = new List<inventory>();
}
