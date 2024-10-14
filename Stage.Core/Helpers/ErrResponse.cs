using System.Text.Json;
using System.Text.Json.Serialization;
using Stage.Core.Translations;

namespace Stage.Core.Helpers;

public class ErrResponseException : Exception
{
    public int StatusCode { get; set; }
    public string MsgKey { get; set; }

    private object[] _args;
    
    public ErrResponseException(string msgKey, int statusCode, params object[] args)
    {
        MsgKey = msgKey;
        StatusCode = statusCode;
        _args = args;
    }


    public string ToJson(HttpContext context)
    {
        var lang = context.Request.Headers["Accept-Language"].ToString().ToLowerInvariant();
        
        return JsonSerializer.Serialize(new
        {
            statusCode = StatusCode,
            msg = Localizer.GetLocalized(MsgKey, lang, _args)
        });
    }
}

public static class ErrResponseThrower
{
    public static void BadRequest(string msgKey = "BAD_REQUEST", params object[] args)
    {
        throw new ErrResponseException(msgKey, 400, args);
    }
    public static void Unauthorized(string msgKey = "UNAUTHORIZED", params object[] args)
    {
        throw new ErrResponseException(msgKey, 401, args);
    }
    public static void Forbidden(string msgKey = "FORBIDDEN", params object[] args)
    {
        throw new ErrResponseException(msgKey, 403, args);
    }
    public static void NotFound(string msgKey = "NOT_FOUND", params object[] args)
    {
        throw new ErrResponseException(msgKey, 404, args);
    }
    public static void Conflict(string msgKey = "CONFLICT", params object[] args)
    {
        throw new ErrResponseException(msgKey, 409, args);
    }
    
    public static void InternalServerErr(string msgKey = "INTERNAL_SERVER_ERROR", params object[] args)
    {
        throw new ErrResponseException(msgKey, 500, args);
    }
}
