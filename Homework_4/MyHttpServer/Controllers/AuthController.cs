using MyHttpServer.Framework.Attributes;

namespace MyHttpServer.Controllers;

[HttpController("auth")]
public class AuthController
{
    [Get("login")]
    public string Login()
    {
        string filePath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "static",
            "login.html");

        return File.ReadAllText(filePath);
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

        string filePath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "static",
            "login.html");
        return File.ReadAllText(filePath);
    }
}