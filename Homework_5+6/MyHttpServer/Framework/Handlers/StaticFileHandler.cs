using System.Net;

namespace MyHttpServer.Framework.Handlers;

public class StaticFileHandler : Handler
{
    public override async Task HandleRequest(HttpListenerContext context)
    {
        var request = context.Request;
        var response = context.Response;

        string path = request.Url.LocalPath;
        bool isFile = path.Contains('.');

        if (isFile)
        {
            try
            {
                string staticDirectory = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "static");

                string relativePath = path.TrimStart('/');

                string filePath = Path.Combine(
                    staticDirectory,
                    relativePath);
                if (!File.Exists(filePath))
                {
                    int separatorIndex = relativePath.IndexOf('/');

                    if (separatorIndex >= 0)
                    {
                        string fallbackPath = Path.Combine(
                            staticDirectory,
                            relativePath.Substring(separatorIndex + 1));

                        if (File.Exists(fallbackPath))
                        {
                            filePath = fallbackPath;
                        }
                    }
                }

                if (!File.Exists(filePath))
                {
                    response.StatusCode = (int)HttpStatusCode.NotFound;
                    response.Close();
                    return;
                }

                FileInfo fileInfo = new FileInfo(filePath);
                response.ContentType =
                    ContentTypes.GetContentType(fileInfo.Extension);

                byte[] buffer = await File.ReadAllBytesAsync(filePath);

                response.ContentLength64 = buffer.Length;

                await response.OutputStream.WriteAsync(buffer);
                response.Close();
                return;
            }
            catch (HttpListenerException)
            {
                return;
            }
        }

        // Передача запроса дальше по цепи
        if (Successor != null)
        {
            await Successor.HandleRequest(context);
        }
    }
}