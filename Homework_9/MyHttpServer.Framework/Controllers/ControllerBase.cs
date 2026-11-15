using System.Net;
using MyHttpServer.Framework.HttpResponses;

namespace MyHttpServer.Framework;

public class ControllerBase
{
    protected HttpListenerContext Context { get; private set; }
    protected string ConnectionString { get; private set; }
    
    internal void SetContext(HttpListenerContext context)
    {
        Context = context;
    }

    internal void SetDbConnection(string connectionString)
    {
        ConnectionString = connectionString;
    }

     protected JsonResult Json(object obj) => new JsonResult(obj);
     protected HtmlResult Html(string html) => new HtmlResult(html);
     
     protected PageResult Page(string path,  object obj) => new PageResult(path, obj);
}