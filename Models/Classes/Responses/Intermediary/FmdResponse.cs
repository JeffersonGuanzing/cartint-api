namespace cartint_api.Models.Classes.Responses.Intermediary;

public class Response
{
    public int? ResponseCode { get; set; }
    public string? ResponseMessage { get; set; }
}

public class FmdResponse : Response
{
    public string? FmdXml { get; set; }
    public string? Base64Image { get; set; }
}