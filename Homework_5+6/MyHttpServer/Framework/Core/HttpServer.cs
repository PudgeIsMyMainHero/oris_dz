using System.Net;
using System.Text;
using System.Text.Json;
using MyHttpServer.Framework.Handlers;

namespace MyHttpServer;

public class HttpServer
{
    private HttpListener server;
    private bool _isListening;
    
    public HttpServer(Settings settings)
    {
        server = new HttpListener();
        server.Prefixes.Add($"http://{settings.Server.Host}:{settings.Server.Port}/{settings.Server.Path}");
    }
    
    
    public void Start()
    {
        server.Start();
        _isListening = true;
        Console.WriteLine("Сервер запущен");
        Listen();
    }
    
    private async Task Listen()
    {
        while (_isListening)
        {
            try
            {
                var context = await server.GetContextAsync();
                _ = ProcessRequestAsync(context);
            }
            catch (HttpListenerException)
            {
                break;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }

    private async Task ProcessRequestAsync(HttpListenerContext context)
    {
        Handler staticFileHandler = new StaticFileHandler();
        Handler controllerHandler = new ControllerHandler();
        Handler notFoundHandler = new NotFoundHandler();
        staticFileHandler.Successor = controllerHandler;
        controllerHandler.Successor = notFoundHandler;
        
        Console.WriteLine($"Пришёл запрос {context.Request.Url}");
        await staticFileHandler.HandleRequest(context);
        
        Console.WriteLine($"Обработан запрос {context.Request.Url}");
    }
/// <summary>
/// 404 handler
/// </summary>
    public void Stop()
    {
        _isListening = false;
        server.Stop();
        Console.WriteLine("Сервер выключен");
    }
}