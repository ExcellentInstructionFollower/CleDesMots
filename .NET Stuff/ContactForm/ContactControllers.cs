using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Mail;

public class ContactController : Controller
{
    [HttpPost("/contact/send")]
    public IActionResult Send(ContactForm form)
    {
        try
        {
            var mail = new MailMessage();
            mail.From = new MailAddress("yourserveremail@example.com");
            mail.To.Add("destination@example.com");
            mail.Subject = form.Subject;
            mail.Body = form.Message;

            var smtp = new SmtpClient("smtp.yourserver.com")
            {
                Port = 587,
                Credentials = new NetworkCredential("yourserveremail@example.com", "yourpassword"),
                EnableSsl = true
            };

            smtp.Send(mail);

            return Content("<h2>Email Sent Successfully</h2>", "text/html");
        }
        catch (Exception ex)
        {
            return Content($"<h2>Error sending email:</h2><pre>{ex.Message}</pre>", "text/html");
        }
    }
}