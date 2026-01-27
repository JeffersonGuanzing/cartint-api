namespace cartint_api.Models.Classes.Helpers.Email;


public class EmailModel
{
    public required string toName { get; set; }
    public required string subject { get; set; }
    public required string content { get; set; }
}