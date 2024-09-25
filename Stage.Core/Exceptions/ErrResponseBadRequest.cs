namespace Stage.Core.Exceptions;

public class ErrResponseBadRequest : ErrResponseException
{
    private static readonly int statusCode = 404;

    public ErrResponseBadRequest(string msgKey = "BAD_REQUEST")
        : base(msgKey, statusCode)
    { }
}