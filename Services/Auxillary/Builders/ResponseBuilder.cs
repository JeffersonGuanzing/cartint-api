using cartint_api.Models.Classes.Responses.Core;
using cartint_api.Services.Auxillary.Builders;
using FluentValidation.Results;
using System.Net;

namespace cartint_api.Services.Builders;

public class ResponseBuilder<T> : BaseResponseBuilder<ResponseBuilder<T>>
{
    private bool _success;
    private bool _returnData;
    private bool _rootTrace;
    private string level = string.Empty;
    private T? data;
    private readonly List<string> traces = new();

    public ResponseBuilder<T> WithSuccess(bool success)
    {
        this._success = success;
        return this;
    }

    public ResponseBuilder<T> WithReturnData(bool returnData)
    {
        this._returnData = returnData;
        return this;
    }

    public ResponseBuilder<T> WithRootTrace(bool isRootTrace)
    {
        this._rootTrace = isRootTrace;
        return this;
    }

    public ResponseBuilder<T> WithLevel(string level)
    {
        this.level = level;
        return this;
    }

    public ResponseBuilder<T> WithData(T? data)
    {
        this.data = data;
        if (data is not null) _returnData = true;
        return this;
    }

    public ResponseBuilder<T> AddTrace(string trace)
    {
        this.traces.Add(trace);
        return this;
    }

    public ResponseBuilder<T> AddTraces(List<string> traces)
    {
        this.traces.AddRange(traces);
        return this;
    }

    public Response<T> Build()
    {
        var response = new Response<T>
        {
            data = data,
            level = level,
            code = code,
            label = label,
            message = message,
            _success = _success,
            _returnData = _returnData,
            _rootTrace = _rootTrace,
            traces = traces
        };

        return response;
    }

    // ---- Error / Success Shorthands ----

    public Response<T> BuildSuccessResponse(HttpStatusCode statusCode, string label, string message, T data)
        => BuildResponse(statusCode, label, message, true, true, data);

    public Response<T> BuildErrorResponse(HttpStatusCode statusCode, string label, string message, T? data = default)
        => BuildResponse(statusCode, label, message, false, false, data);

    public Response<T> BuildErrorResponse(
        HttpStatusCode statusCode,
        string label,
        string message,
        string trace,
        string level,
        T? data = default)
    {
        return this
            .WithCode((int)statusCode)
            .WithLabel(label)
            .WithMessage($"An error occurred while processing the request: {message}")
            .AddTrace(trace)
            .WithReturnData(false)
            .WithRootTrace(true)
            .WithSuccess(false)
            .WithLevel(level)
            .WithData(data)
            .Build();
    }

    private Response<T> BuildResponse(HttpStatusCode statusCode, string label, string message, bool returnData, bool success, T? data)
    {
        return this
            .WithCode((int)statusCode)
            .WithLabel(label)
            .WithMessage(message)
            .WithReturnData(returnData)
            .WithSuccess(success)
            .WithData(data)
            .Build();
    }

    // ---- Validation ----

    public Response<T> HandleValidationError(ValidationResult result)
        => HandleValidationError(result.Errors.Select(e => e.ErrorMessage).ToList());

    public Response<T> HandleValidationError(List<string> errors)
    {
        return this
            .WithCode((int)HttpStatusCode.BadRequest)
            .WithLabel("Validation Error")
            .WithMessage("One or more validation errors occurred.")
            .AddTraces(errors)
            .WithRootTrace(true)
            .WithReturnData(false)
            .WithSuccess(false)
            .WithLevel("Validator")
            .WithData(default)
            .Build();
    }

    // ---- Exceptions ----

    public Response<T> HandleResponseException(ResponseException<T> ex)
    {
        var response = ex.ResponseData;
        return this
            .WithCode((int)HttpStatusCode.InternalServerError)
            .WithLabel("Internal Server Error - Propagation")
            .WithMessage("An error occurred while processing the request.")
            .AddTraces(response.traces ?? [])
            .WithRootTrace(false)
            .WithReturnData(false)
            .WithSuccess(false)
            .WithLevel(response.level)
            .WithData(default)
            .Build();
    }

    public Response<T> HandleGeneralException(Exception e)
    {
        return this
            .WithCode((int)HttpStatusCode.InternalServerError)
            .WithLabel("Internal Server Error")
            .WithMessage($"An error occurred while processing the request. Error: {e.Message}")
            .WithRootTrace(true)
            .WithReturnData(false)
            .WithSuccess(false)
            .WithLevel("Exception")
            .WithData(default)
            .Build();
    }

}