using System;
using System.Collections.Generic;
using NodaTime;

namespace cartint_api.Models.Entities;

public partial class payment_status
{
    public Guid guid { get; set; }

    public string status { get; set; } = null!;

    public Instant? created_at { get; set; }

    public virtual ICollection<bookings> bookings { get; set; } = new List<bookings>();
}
