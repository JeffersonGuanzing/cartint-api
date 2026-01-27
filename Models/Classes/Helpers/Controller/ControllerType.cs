namespace cartint_api.Models.Classes.Helpers.Controller;

public class GetPropertyCountPerOwnerInput
{
    public DateTime? date_from { get; set; }
    public DateTime? date_to { get; set; }
}

public class GetUserAccessRequestInput
{
    public Guid? user_id { get; set; }
}
