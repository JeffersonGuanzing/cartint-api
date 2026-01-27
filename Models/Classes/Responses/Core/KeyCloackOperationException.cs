using System.Net;

namespace cartint_api.Models.Classes.Responses.Core;

public class KeyCloakOperationException : Exception
{
    public string Operation { get; }
    public HttpStatusCode? StatusCode { get; }

    public KeyCloakOperationException(string message, string operation, Exception innerException = null, HttpStatusCode? statusCode = null)
        : base(message, innerException)
    {
        Operation = operation;
        StatusCode = statusCode;
    }
}
