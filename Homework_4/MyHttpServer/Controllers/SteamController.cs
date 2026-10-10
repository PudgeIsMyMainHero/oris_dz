/*using System.Net;
using System.Net.Mail;
using HtmlAgilityPack;
using MyHttpServer.Framework;
using MyHttpServer.Framework.Attributes;

namespace MyHttpServer.Controllers;

[HttpController("steam")]
public class SteamController : ControllerBase
{
    [Get("send")]
    public void Send(string to, string heroes)
    {
        /#1#/ отправитель - устанавливаем адрес и отображаемое в письме имя
        MailAddress from = new MailAddress("somemail@gmail.com", "Tom");
        // кому отправляем
        // создаем объект сообщения
        MailMessage m = new MailMessage(from, to);
        // тема письма
        m.Subject = "Тест";
        // текст письма
        m.Body = "<h2>Письмо-тест работы smtp-клиента</h2>";
        // письмо представляет код html
        m.IsBodyHtml = true;
        // адрес smtp-сервера и порт, с которого будем отправлять письмо
        SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
        // логин и пароль
        smtp.Credentials = new NetworkCredential("somemail@gmail.com", "mypassword");
        smtp.EnableSsl = true;
        smtp.Send(m);#1#
    }
    
    public void asdasda(string hero)
    {
        var html = @$"https://steamcommunity.com/market/search?category_Hero=npc_dota_hero_{hero}&appid=570";

        HtmlWeb web = new HtmlWeb();

        var htmlDoc = web.Load(html);

        var node = htmlDoc.DocumentNode.SelectSingleNode("//head/title");

        Console.WriteLine("Node Name: " + node.Name + "\n" + node.OuterHtml);
    }
    
}*/