using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Framework.Services;
//using Microsoft.Extensions.Configuration;

namespace Framework.Repositories
{

    public class EmailSender : IEmailSender
    {
    //    private readonly IConfiguration _configuration;

    //    public EmailSender(IConfiguration configuration)
    //    {
    //        _configuration = configuration;
    //    }

    //    public async Task SendEmailAsync(string email, string subject, string message)
    //    {
    //        // بارگذاری تنظیمات ایمیل از appsettings.json
    //        var smtpServer = _configuration["EmailSettings:SmtpServer"];
    //        var smtpPort = int.Parse(_configuration["EmailSettings:SmtpPort"]);
    //        var smtpUser = _configuration["EmailSettings:SmtpUser"];
    //        var smtpPassword = _configuration["EmailSettings:SmtpPassword"];
    //        var fromAddress = _configuration["EmailSettings:FromAddress"];
    //        var fromName = _configuration["EmailSettings:FromName"];

    //        // تنظیمات SMTP
    //        using (var client = new SmtpClient(smtpServer)
    //        {
    //            Port = smtpPort,
    //            Credentials = new NetworkCredential(smtpUser, smtpPassword),
    //            EnableSsl = false,
    //            UseDefaultCredentials = false

    //        })
    //        {
    //            var mailMessage = new MailMessage
    //            {
    //                From = new MailAddress(fromAddress, fromName),
    //                Subject = subject,
    //                Body = message,
    //                IsBodyHtml = true // اگر متن HTML باشد
    //            };
    //            mailMessage.To.Add(email); // اضافه کردن گیرنده

    //            await client.SendMailAsync(mailMessage); // ارسال ایمیل
    //        }
    //    }
    
    }
}
