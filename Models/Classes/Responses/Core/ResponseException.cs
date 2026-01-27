namespace cartint_api.Models.Classes.Responses.Core;

public class ResponseException<T> : Exception
{
    public Response<T> ResponseData { get; private set; }

    public ResponseException(string message, Response<T> responseData) : base(message)
    {
        ResponseData = responseData;
    }
}