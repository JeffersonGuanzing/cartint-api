
using cartint_api.Models.Classes.Responses.Core;
using System.Net;

namespace cartint_api.Services.Auxillary.Builders;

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

    public Response<T> HandleValidationError(List<string> errors)
    {
        return WithCode(Convert.ToInt32(HttpStatusCode.BadRequest))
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

    public Response<T> HandleResponseException(ResponseException<T> responseException)
    {
        var responseData = responseException.ResponseData;
        return WithCode(Convert.ToInt32(HttpStatusCode.InternalServerError))
            .WithLabel("Internal Server Error - Propagation")
            .WithMessage("An error occurred while processing the request.")
            .AddTraces(responseData.traces ?? new List<string>())
            .WithRootTrace(false)
            .WithReturnData(false)
            .WithSuccess(false)
            .WithLevel(responseData.level)
            .WithData(default)
            .Build();
    }

    public Response<T> ThrowHandleResponseException(ResponseException<T>? responseException, String? addedTrace = null)
    {
        var responseData = responseException?.ResponseData;

        var throwResponse = new Response<T>()
        {
            data = default,
            level = responseData.level,
            code = responseData.code,
            label = responseData.label,
            message = responseData.message,
            _success = false,
            _returnData = false,
            _rootTrace = false,
            traces = responseData.traces
        };

        if (addedTrace is not null) throwResponse.traces.Add(addedTrace);

        throw new ResponseException<T>("An error occurred while processing the request.", throwResponse);
    }


    public Response<T> HandleGeneralException(Exception e)
    {
        return WithCode(Convert.ToInt32(HttpStatusCode.InternalServerError))
            .WithLabel("Internal Server Error")
            .WithMessage("An error occurred while processing the request. Error: " + e.Message)
            .WithRootTrace(true)
            .WithReturnData(false)
            .WithSuccess(false)
            .WithLevel("Exception")
            .WithData(default)
            .Build();
    }
}