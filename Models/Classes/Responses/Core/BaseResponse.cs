namespace cartint_api.Models.Classes.Responses.Core;

public class BaseResponse(int code, string label, string message)
{
    public int code { get; set; } = code;
    public string label { get; set; } = label;
    public string message { get; set; } = message;
}