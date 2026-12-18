using System.Net;
using MyHttpServer.Authentication;
using MyHttpServer.Framework.HttpResponses;

namespace MyHttpServer.Framework;

public class ControllerBase
{
    protected HttpListenerContext Context { get; private set; }
    protected string ConnectionString { get; private set; }
    
    protected IUserSessionService SessionService { get; private set; }

    internal void Initialize(HttpListenerContext context, string connectionString, IUserSessionService sessionService)
    {
        Context = context;
        ConnectionString = connectionString;
        SessionService = sessionService;
        
    }

     protected JsonResult Json(object obj) => new JsonResult(obj);
     protected HtmlResult Html(string html) => new HtmlResult(html);
     
     protected PageResult Page(string path,  object obj) => new PageResult(path, obj);
}