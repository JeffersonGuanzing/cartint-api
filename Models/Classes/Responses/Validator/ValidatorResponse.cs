using cartint_api.Models.Classes.Responses.Core;

namespace cartint_api.Models.Classes.Responses.Validator;

public class ValidatorResponse(int code, string label, string message, int errorCount, List<string> errors)
    : BaseResponse(code, label, message)
{
    public int errorCount { get; set; } = errorCount;
    public List<string> errors { get; set; } = errors;
}