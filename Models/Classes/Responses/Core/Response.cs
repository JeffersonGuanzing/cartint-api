using System.Net;

namespace cartint_api.Models.Classes.Responses.Core;

public class Response<T>(
    T? data = default,
    string level = "",
    int code = 0,
    string label = "",
    string message = "")
    : BaseResponse(code, label, message)
{
    public T? data { get; set; } = data;
    public string level { get; set; } = level;
    public List<string>? traces { get; set; } = new();
    public bool _rootTrace { get; set; }
    public bool _success { get; set; }
    public bool _returnData { get; set; }
}