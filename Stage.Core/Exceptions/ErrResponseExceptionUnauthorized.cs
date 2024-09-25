namespace Stage.Core.Exceptions;

public class ErrResponseExceptionUnauthorized : ErrResponseException
{
     private static readonly string baseMsgEn = " Unauthorized";
     private static readonly string baseMsgAr = " غير مصرح";
     private static readonly string baseMsgKu = " بێ مۆڵەت";
     private static readonly int statusCode = 401;
     
    public ErrResponseExceptionUnauthorized(string msgKey = "UNAUTHORIZED")
        : base(msgKey, statusCode)
    { }
}