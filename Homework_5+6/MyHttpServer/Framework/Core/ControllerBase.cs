using System.Net;
using MyHttpServer.Framework.HttpResponses;

namespace MyHttpServer.Framework.Core;

public class ControllerBase
{
    protected HttpListenerContext Context { get; private set; }
    
    internal void SetContext(HttpListenerContext context)
    {
        Context = context;
    }

    protected JsonResult Json(object obj) => new JsonResult(obj);
    
    protected HtmlResult Html(string html) => new HtmlResult(html);
}