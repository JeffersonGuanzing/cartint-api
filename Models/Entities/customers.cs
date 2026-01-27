using System;
using System.Collections.Generic;
using NodaTime;

namespace cartint_api.Models.Entities;

public partial class customers
{
    public Guid guid { get; set; }

    public string first_name { get; set; } = null!;

    public string last_name { get; set; } = null!;

    public string email { get; set; } = null!;

    public string phone { get; set; } = null!;

    public string? address { get; set; }

    public string? city { get; set; }

    public string? postal_code { get; set; }

    public Instant? created_at { get; set; }

    public Instant? updated_at { get; set; }

    public virtual ICollection<bookings> bookings { get; set; } = new List<bookings>();

    public virtual ICollection<reviews> reviews { get; set; } = new List<reviews>();

    public virtual ICollection<vehicles> vehicles { get; set; } = new List<vehicles>();
}
