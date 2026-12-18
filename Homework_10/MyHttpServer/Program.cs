using System;
using System.Net;
using System.Text;
using System.Text.Json;
using MiniTemplateEngine;
using MyHttpServer;
using MyHttpServer.Authentication;
using MyHttpServer.Services.Authentication;

Settings settings = new Settings();
if (File.Exists("settings.json"))
{
    string settingsJson = File.ReadAllText("settings.json");
    settings = JsonSerializer.Deserialize<Settings>(settingsJson)
               ?? throw new Exception("Некорректный settings.json");
}

IUserSessionService sessionService = new UserSessionService();
HttpServer server = new HttpServer(settings, sessionService);
server.Start();
while (true)
{
    string? command =  Console.ReadLine();
    if (command != null && command.Equals("shutdown"))
    {
        server.Stop();
        break;
    }
}