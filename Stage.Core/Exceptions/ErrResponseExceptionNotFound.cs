namespace Stage.Core.Exceptions;

public class ErrResponseExceptionNotFound : ErrResponseException
{
    private static readonly string baseMsgEn = " Not Found";
    private static readonly string baseMsgAr = " غير موجود";
    private static readonly string baseMsgKu = " نەدۆزرایەوە";
    private static readonly int statusCode = 404;

    public ErrResponseExceptionNotFound(string msgKey = "NOT_FOUND")
        : base(msgKey, statusCode)
    { }
}