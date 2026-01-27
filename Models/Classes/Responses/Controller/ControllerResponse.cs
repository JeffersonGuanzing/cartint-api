namespace cartint_api.Models.Classes.Responses.Controller;

public class GetPropertyCountPerOwnerResponse
{
    public ICollection<GetPropertyCountPerOwnerData>? data { get; set; }
}

public class GetPropertyCountPerOwnerData
{
    public Guid? owner_id { get; set; }
    public string? owner_full_name { get; set; }
    public int? property_count { get; set; }
}

public class GetUserAccessResponse
{
    public ICollection<GetUserAccessData>? data { get; set; }
}

public class GetUserAccessData
{
    public string? user_type { get; set; }
    public string? module { get; set; }
    public string? access { get; set; }
}

public class GetPropertyCountPerZoneResponse
{
    public ICollection<GetPropertyCountPerZoneData>? data { get; set; }
}

public class GetPropertyCountPerZoneData
{
    public string? zone_id { get; set; }
    public string? zone_name { get; set; }
    public string? property_count { get; set; }
}
