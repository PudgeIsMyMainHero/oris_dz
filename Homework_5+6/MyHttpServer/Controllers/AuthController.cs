using MyHttpServer.Framework.Attributes;
using MyHttpServer.Framework.Core;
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
        string html = File.ReadAllText(filePath);
        return Html(html);
    }

    [Post("login")]
    public string Login(
        [FromForm] string login,
        [FromForm] string password,
        [FromQuery] string? source = null)
    {
        Console.WriteLine($"Пользователь ввёл логин: {login}");
        Console.WriteLine($"Пользователь ввёл пароль: {password}");
        Console.WriteLine($"query: {source ?? "не указан"}");

        return "Данные получены";
    }
}