using System;
using System.Collections.Generic;
using NodaTime;

namespace cartint_api.Models.Entities;

public partial class inventory
{
    public Guid guid { get; set; }

    public string item_name { get; set; } = null!;

    public Guid? item_type_id { get; set; }

    public string? description { get; set; }

    public decimal quantity_in_stock { get; set; }

    public string? unit_of_measure { get; set; }

    public decimal? reorder_level { get; set; }

    public decimal? unit_cost { get; set; }

    public string? supplier { get; set; }

    public LocalDate? last_restocked { get; set; }

    public Instant? created_at { get; set; }

    public Instant? updated_at { get; set; }

    public virtual ICollection<inventory_usage> inventory_usage { get; set; } = new List<inventory_usage>();

    public virtual item_type? item_type { get; set; }
}
