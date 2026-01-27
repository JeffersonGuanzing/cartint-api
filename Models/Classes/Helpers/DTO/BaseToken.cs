namespace cartint_api.Models.Classes.Helpers.DTO;

public class BaseToken
{
    public required Guid user { get; set; }
    public required string ip { get; set; }
}