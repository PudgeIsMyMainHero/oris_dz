using System.Net;
using MyHttpServer.Framework;
using MyHttpServer.Framework.Attributes;
using MyHttpServer.Framework.HttpResponses;

namespace MyHttpServer.Controllers;

[HttpController("auth")]
public class AuthController : ControllerBase
{
    [Get("login")]
    public IHttpResponseTypeResult Login()
    {
        string filePath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "static",
            "login.html");

        return Html(File.ReadAllText(filePath));
    }

    [Post("login")]
    public IHttpResponseTypeResult Login(
        [FromForm] string login,
        [FromForm] string password)
    {
        const string testLogin = "student";
        const string testPassword = "test123";

        if (login != testLogin ||
            password != testPassword)
        {
            Context.Response.StatusCode = 401;
            return new JsonResult(
                new
                {
                    Success = false,
                    Message = "Неверный логин или пароль"
                });
        }

        int userId = 1;

        string sessionId =
            SessionService.CreateSession(userId);

        var cookie = new Cookie(
            "sessionId",
            sessionId,
            "/")
        {
            HttpOnly = true,
            Secure = Context.Request.IsSecureConnection,
            Expires = DateTime.UtcNow.AddMinutes(30)
        };

        Context.Response.SetCookie(cookie);

        return Json(new
        {
            Success = true,
            Message = "Вход выполнен"
        });
    }
    
    [Get("logout")] // get для работы
    public IHttpResponseTypeResult Logout()
    {
        string? sessionId =
            Context.Request.Cookies["sessionId"]?.Value;

        SessionService.RemoveSession(sessionId);

        var cookie = new Cookie(
            "sessionId",
            string.Empty,
            "/")
        {
            HttpOnly = true,
            Secure = Context.Request.IsSecureConnection,
            Expires = DateTime.UtcNow.AddDays(-1)
        };

        Context.Response.SetCookie(cookie);

        return Json(new
        {
            Success = true,
            Message = "Выход выполнен"
        });
    }
}