using System.Net;
using System.Text;
using System.Text.Json;

namespace MyHttpServer.Framework.HttpResponses;

public class HtmlResult : IHttpResponseTypeResult
{
    private readonly string _data;

    public HtmlResult(string data)
    {
        _data = data;
    }
    
    public byte[] Execute(HttpListenerContext context)
    {
        var json = JsonSerializer.Serialize(_data);
        byte[] buffer = Encoding.UTF8.GetBytes(json);
        context.Response.ContentType = "text/html";
        return buffer;
    }

}