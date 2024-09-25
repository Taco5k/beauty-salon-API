namespace Stage.Core.Exceptions;

public class ErrResponseExceptionWrongPassword : ErrResponseException
{
      private static readonly string baseMsgEn = " Wrong Password";
      private static readonly string baseMsgAr = " رمز خاطئ";
      private static readonly string baseMsgKu = " وشەی تێپەر هەڵەیە";
      private static readonly int statusCode = 401;
      
    public ErrResponseExceptionWrongPassword(string msgKey = "WRONG_PASSWORD")
        : base(msgKey, statusCode)
    { }
}