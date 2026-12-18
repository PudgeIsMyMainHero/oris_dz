using MyHttpServer.Framework;
using MyHttpServer.Framework.Attributes;
using MyHttpServer.Framework.HttpResponses;

namespace MyHttpServer.Controllers;

[HttpController("user")]
public class UserController : ControllerBase
{
    [Get("profile")]
    [Authorize]
    public IHttpResponseTypeResult Profile()
    {
        return Html("<h1>Личный кабинет</h1>");
    }
}