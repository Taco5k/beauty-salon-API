namespace Stage.Core.Exceptions;

public class ErrResponseExceptionInternalErr : ErrResponseException
{
    private static readonly int statusCode = 500;

    public ErrResponseExceptionInternalErr(string msgKey = "INTERNAL_SERVER_ERR")
        : base(msgKey, statusCode)
    { }
}
