using System.Net;
using MyHttpServer.Framework.HttpResponses;

namespace MyHttpServer.Framework;

public class ControllerBase
{
    protected HttpListenerContext Context { get; private set; }
    
    internal void SetContext(HttpListenerContext context)
    {
        Context = context;
    }

    // protected Json Json(object obj) => new JsonResult(obj);
    //
    // protected Html Json(string html) => new HtmlResult(html);
}