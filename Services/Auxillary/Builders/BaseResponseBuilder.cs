namespace cartint_api.Services.Auxillary.Builders;

public class BaseResponseBuilder<TBuilder> where TBuilder : BaseResponseBuilder<TBuilder>
{
    protected int code { get; set; }
    protected string label { get; set; } = string.Empty;
    protected string message { get; set; } = string.Empty;

    public TBuilder WithCode(int code)
    {
        this.code = code;
        return (TBuilder)this;
    }

    public TBuilder WithLabel(string label)
    {
        this.label = label;
        return (TBuilder)this;
    }

    public TBuilder WithMessage(string message)
    {
        this.message = message;
        return (TBuilder)this;
    }
}