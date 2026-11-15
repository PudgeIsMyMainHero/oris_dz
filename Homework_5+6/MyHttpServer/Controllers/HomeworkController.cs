using System.Net;
using System.Net.Mail;
using MyHttpServer.Framework;
using MyHttpServer.Framework.Attributes;
using MyHttpServer.Framework.Core;


namespace MyHttpServer.Controllers;
[HttpController("home-work")]
public class HomeworkController : ControllerBase
{
    [Get("send")]
    public async Task SendMailAsync([FromQuery] string to)
    {
        // отправитель - устанавливаем адрес и отображаемое в письме имя
        MailAddress from = new MailAddress("AVSvateev@kpfu.ru", "Сватеев Арсений");
        // кому отправляем
        MailAddress mail = new MailAddress(to);
        // создаем объект сообщения
        MailMessage m = new MailMessage(from, mail);
        // тема письма
        m.Subject = "Дз Сватеев Арсений 11-541";
        // текст письма
        m.Body = "<h2>ЧЕРЕЗ C# ПИСЬМОМ ОТПРАВЛЯЮ ДЗ, я никогда бы не подумал, что могу так</h2>";
        var filePath = Path.Combine(Directory.GetCurrentDirectory() + "/project.zip");
        try
        {
            m.Attachments.Add(new Attachment(filePath));
        }
        catch(Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
        // письмо представляет код html
        m.IsBodyHtml = true;
        // адрес smtp-сервера и порт, с которого будем отправлять письмо
        SmtpClient smtp = new SmtpClient("smtp.yandex.com", 587);
        // логин и пароль
        smtp.Credentials = new NetworkCredential("AVSvateev@kpfu.ru", "dshhhtfeiijmdjua");
        smtp.EnableSsl = true;
        await smtp.SendMailAsync(m);
    }
}