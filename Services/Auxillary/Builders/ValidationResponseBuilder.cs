using cartint_api.Models.Classes.Responses.Validator;

namespace cartint_api.Services.Auxillary.Builders;

public class ValidatorResponseBuilder : BaseResponseBuilder<ValidatorResponseBuilder>
{
    private int errorCount { get; set; }
    private List<string> errors { get; set; } = new();

    public ValidatorResponseBuilder WithErrorCount(int errorCount)
    {
        this.errorCount = errorCount;
        return this;
    }

    public ValidatorResponseBuilder WithErrors(List<string> errors)
    {
        this.errors = errors;
        return this;
    }

    public ValidatorResponse Build()
    {
        return new ValidatorResponse(code, label, message, errorCount, errors);
    }
}