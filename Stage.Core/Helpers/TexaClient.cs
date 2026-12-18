using System.Text;
using Newtonsoft.Json;

namespace Stage.Core.Helpers;

public static class TexaClient
{
    private static string _url;
    private static string _code;

    public static void Init(string url, string code)
    {
        _url = url;
        _code = code;
    }

    public static async Task Send(string to, string msg, string? imgUrl = null)
    {
        // No SMS gateway configured (local or demo): don't send anything
        if (string.IsNullOrEmpty(_url) || string.IsNullOrEmpty(_code))
            return;

        // if the phoneNumber starts with 0 remove it and add +964 
        if (to.StartsWith("0"))
        {
            to = "+964" + to[1..];
        }
        // if the phonenumber starts with +9640 remove the 0
        else if (to.StartsWith("+9640"))
        {
            to = "+964" + to[5..];
        }
      
        using (HttpClient client = new HttpClient())
        {
            var reqBody = new
            {
                phoneNumbers = new[] { to },
                content = msg,
                projectCode = _code,
                imageUrl = imgUrl
            };
            var reqBodyJson = JsonConvert.SerializeObject(reqBody);
            var reqMsg = new HttpRequestMessage(HttpMethod.Post, _url)
            {
                Content = new StringContent(reqBodyJson, Encoding.UTF8, "application/json-patch+json")
            }; //I just want a string for a curl of this fucking thing
            string curl = $"curl -X {reqMsg.Method.Method} {reqMsg.RequestUri} " + string.Join(" ", reqMsg.Headers.Select(h => $"-H \"{h.Key}: {string.Join(", ", h.Value)}\"")) + (reqMsg.Content != null ? $" -d \"{reqMsg.Content.ReadAsStringAsync().Result}\"" : "");

            try
            {
                var res = await client.SendAsync(reqMsg);
            }
            catch
            {
                // ignored
            }
        }
    }
}