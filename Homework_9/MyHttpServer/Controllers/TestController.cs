using MyHttpServer.Entities;
using MyHttpServer.Framework;
using MyHttpServer.Framework.Attributes;
using MyHttpServer.Framework.HttpResponses;
using ORM;

namespace MyHttpServer.Controllers;
[HttpController("Test")]
public class TestController : ControllerBase
{
    [Get("html")]
    public IHttpResponseTypeResult Index()
    {
        return Html("<h1>Hello World</h1>");
    }
 
    [Get("json")]
    public IHttpResponseTypeResult Info()
    {
        var obj = new
        {
            Id = 1,
            Message = "Hello World!",
            Success = true
        };
        return Json(obj);
    }

    [Get("users")]
    public IHttpResponseTypeResult Users()
    {
        var ormContext = new OrmContext(ConnectionString);
        var users = ormContext.GetAllAsync<User>("users").Result.ToArray();
        return Page("Templates/UsersList.html", new { Users = users });
    }
}