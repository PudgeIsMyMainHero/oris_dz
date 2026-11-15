using MiniTemplateEngine;
using MyHttpServer.Framework;
using MyHttpServer.Framework.Attributes;
using MyHttpServer.Framework.HttpResponses;

namespace MyHttpServer.Controllers;

[HttpController("test")]
public class TemplaterTestController : ControllerBase
{
    [Get("users")]
    public IHttpResponseTypeResult Users()
    {
        var user1 = new UserTestModel
        {
            Name = "Арсений",
            Age = 19,
            IsActive = true
        };
        var user2 = new UserTestModel
        {
            Name = "Арсений II",
            Age = 21,
            IsActive = true
        };
        var user3 = new UserTestModel
        {
            Name = "Арсений III",
            Age = 21,
            IsActive = false
        };
        var users = new UserTestModel[]  { user1, user2, user3 };
        HtmlTemplateRenderer renderer = new HtmlTemplateRenderer();
        string html = renderer.RenderFromFile("Templates/UsersList.html", new {Users = users});
        return Html(html);
    }
}

public class UserTestModel
{
    public string Name { get; set; }
    public int Age { get; set; }
    public bool IsActive { get; set; }
}