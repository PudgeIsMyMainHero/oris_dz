using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using MiniTemplateEngine;
using MyHttpServer.Framework;
using MyHttpServer.Framework.Attributes;

namespace MyHttpServer.Controllers;
[HttpController("gamecatalogue")]
public class GamesController : ControllerBase
{
    public List<Game> Games = new List<Game>();
    private string gamesPath = "games.json";
    private void ReadGames()
    {
        string json = File.ReadAllText(gamesPath);
        Games = JsonSerializer.Deserialize<List<Game>>(json);
    }
    [Get("games")]
    public string GetGames([FromQuery] string platform)
    {
        ReadGames();
        List<Game> filteredGames = Games.Where(g => g.Platform == platform).ToList();
        HtmlTemplateRenderer renderer = new HtmlTemplateRenderer();
        string htmlTemplate = """
                              <h1>Список игр</h1>
                              <ul>
                              $foreach (game in Games)
                                  <li>${game.Title}</li>
                              $endforeach
                              </ul>
                              """;
        return renderer.RenderFromString(htmlTemplate, new {Games = filteredGames } );
    }
    [Get("details")]
    public string GetDetails([FromQuery] string id)
    {
        ReadGames();
        Game game = Games.FirstOrDefault(g => g.Id == id);
        if (game == null)
        {
            return "<h1>Игра не найдена<h1>";
        }
        HtmlTemplateRenderer renderer = new HtmlTemplateRenderer();

        string htmlTemplate = """
                              <h1>${Title}</h1>
                              <p>Платформа: ${Platform}</p>
                              <p>Статус: ${Status}</p>
                              """;

        return renderer.RenderFromString(htmlTemplate, game);
    }

    private void SaveGames()
    {
        string json = JsonSerializer.Serialize(Games);

        File.WriteAllText(gamesPath, json);
    }
    [Get("create")]
    public string CreateGame([FromQuery] string title, [FromQuery] string platform)
    {
        ReadGames();
        Game newGame = new Game
        {
            Id = (Games.Count + 1).ToString(),
            Title = title,
            Platform = platform,
            Status ="not_completed"
        };
        Games.Add(newGame);
        SaveGames();
        return GetGames(platform);
    }
    [Put("update")]
    public void UpdateGame([FromQuery] string id)
    {
        
    }
}