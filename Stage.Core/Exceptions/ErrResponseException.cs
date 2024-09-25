using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Stage.Core.Translations;

namespace Stage.Core.Exceptions;

public class ErrResponseException : Exception
{
    public int StatusCode { get; set; }
    public string MsgKey { get; set; }
    
    public ErrResponseException(string msgKey, int statusCode)
    {
        MsgKey = msgKey;
        StatusCode = statusCode;
    }


    public string ToJson(HttpContext context)
    {
        var lang = context.Request.Headers["Accept-Language"].ToString().ToLowerInvariant();
        
        return JsonSerializer.Serialize(new
        {
            statusCode = StatusCode,
            //msg = string.IsNullOrEmpty(msg) ? MsgEn : msg
            msg = Localizer.GetLocalized(MsgKey, lang)
        });
    }
}