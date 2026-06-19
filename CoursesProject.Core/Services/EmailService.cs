using System.Net;
using System.Net.Mail;
using RestSharp;
using System.ServiceModel.Channels;

namespace CoursesProject.Core.Services;

public class EmailService
{
    public Task SendConfirmationEmail(string emailTo, string confirmationCode)
    {
        // var to = new { email = "coursesproject15@gmail.com" };
        // var from = new { email = "mailtrap@demomailtrap.com", name = "Mailtrap Test" };
        // var args = new
        // {
        //     from = from,
        //     to = new[] { to },
        //     subject = "Welcome to Courses Project - Please verify your email",
        //     text = $"Thank you for signing up. Please verify your email by using this code: {confirmationCode}",
        //     category = "Integration Test"
        // };
        var subject = "Welcome to Courses Project - Please verify your email";
        var text = $"Thank you for signing up. Please verify your email by using this code: {confirmationCode}";
        SendEmail(emailTo, subject, text, false);
        return Task.CompletedTask;
        //
        // var client = new RestClient("https://send.api.mailtrap.io/api/send");
        // var request = new RestRequest();
        // request.AddHeader("Authorization", "Bearer 56105c12a28bf2c9dc4d051014249b1a");
        // request.AddHeader("Content-Type", "application/json");
        // request.AddParameter("application/json", Newtonsoft.Json.JsonConvert.SerializeObject(args), ParameterType.RequestBody);
        // await client.PostAsync(request);
    }
    
    public Task SendPasswordReset(string emailTo, string newPassword)
    {
        var subject = "Password Reset";
        var text = $"Your Password has been reset to: {newPassword}";
        SendEmail(emailTo, subject, text, false);
        return Task.CompletedTask;
        
    }

    public Task SendQuickContactToInstructor(string emailTo, string name, string email, string phone,
        string topic, string message)
    {
        var to = new { email = "coursesproject15@gmail.com" };
        var from = new { email = "mailtrap@demomailtrap.com", name = "Mailtrap Test" };
        var args = new
        {
            from = from,
            to = new[] { to },
            subject = "New Quick Contact from a Student",
            text = $"Hello,\r\n" +
                   $"\r\n" +
                   $"You have received a new Quick Contact:\r\n" +
                   $"Name: {name}\r\n" +
                   $"Email: {email}\r\n" +
                   $"Phone: {phone}\r\n" +
                   $"Topic: {topic}\r\n" +
                   $"Message: {message}\r\n",
            category = "Integration Test"
        };

        SendEmail(emailTo, args.subject, args.text, false);
        return Task.CompletedTask;
    }

    public Task SendQuickContactToBecome(string name, string email, string topic, string message)
    {
        var to = new { email = "coursesproject15@gmail.com" };
        var from = new { email = "mailtrap@demomailtrap.com", name = "Mailtrap Test" };
        var args = new
        {
            from = from,
            to = new[] { to },
            subject = "New Quick Contact from a Student",
            text = $"Hello,\r\n" +
                   $"\r\n" +
                   $"You have received a new Quick Contact:\r\n" +
                   $"Name: {name}\r\n" +
                   $"Email: {email}\r\n" +
                   $"Topic: {topic}\r\n" +
                   $"Message: {message}\r\n",
            category = "Integration Test"
        };

        SendEmail(GlobalSettings.AdminEmail, args.subject, args.text, false);
        return Task.CompletedTask;
    }


    public Task SendQuickContactToSub( string email)
    {
        string message = "Notify me for new events and updates";
        var to = new { email = "coursesproject15@gmail.com" };
        var from = new { email = "mailtrap@demomailtrap.com", name = "Mailtrap Test" };
        var args = new
        {
            from = from,
            to = new[] { to },
            subject = "New Quick Contact from a Student",
            text = $"Hello,\r\n" +
                   $"\r\n" +
                   $"You have recieved a new Quick Contact:\r\n" +
                   $"Email: {email}\r\n" +
                   $"Message: {message}\r\n",
            category = "Integration Test"
        };

        SendEmail(GlobalSettings.AdminEmail, args.subject, args.text, false);
        return Task.CompletedTask;
    }

    private void SendEmail(string toEmail, string subject, string body, bool isHtml)
    {
        var smtpClient = new SmtpClient("smtp-mail.outlook.com")
        {
            Port = 587,
            Credentials = new NetworkCredential("courses-project@outlook.com", "tdz1zdj@ujv.EBD2cep"),
            EnableSsl = true,
        };

        var mailMessage = new MailMessage
        {
            From = new MailAddress("courses-project@outlook.com"),
            Subject = subject,
            Body = body,
            IsBodyHtml = isHtml,
        };
        mailMessage.To.Add(toEmail);

        smtpClient.Send(mailMessage);
    }
}