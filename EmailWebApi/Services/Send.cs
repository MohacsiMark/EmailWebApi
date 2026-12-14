using EmailWebApi.Models.DTOs;
using EmailWebApi.Services.Interfaces;
using MailKit;
using MailKit.Net.Smtp;
using MimeKit;
using MimeKit.Text;

namespace EmailWebApi.Services
{
    public class Send : ISend
    {
        private readonly IConfiguration _configuration;

        public Send(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public Task<object> SaveEmail(SendMailDTO sendMailDTO)
        {
            throw new NotImplementedException();
        }

        public void SendMail(SendMailDTO sendMailDTO)
        {
            var email = new MimeMessage();

            email.From.Add(MailboxAddress.Parse(
                _configuration.GetSection("EmailSettings:EmailUserName").Value));

            email.To.Add(MailboxAddress.Parse(sendMailDTO.To));
            email.Subject = sendMailDTO.Subject;
            email.Body = new TextPart(TextFormat.Html)
            {
                Text = sendMailDTO.Body
            };

            using var smtp = new SmtpClient();

            smtp.Connect(
                _configuration.GetSection("EmailSettings:EmailHost").Value,
                587,
                MailKit.Security.SecureSocketOptions.StartTls
            );

            smtp.Authenticate(
                _configuration.GetSection("EmailSettings:EmailUserName").Value,
                _configuration.GetSection("EmailSettings:EmailPassword").Value
            );

            smtp.Send(email);
            smtp.Disconnect(true);
        }
    }
}