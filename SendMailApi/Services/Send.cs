using MailKit;
using MimeKit;
using SendMailApi.Models.Dtos;
using SendMailApi.Services.Interfaces;

namespace SendMailApi.Services
{
    public class Send : ISend
    {
        private readonly IConfiguration _configuration;

        public Send(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public Task<object> SaveEmail(SendMailDto mailDto)
        {
            throw new NotImplementedException();
        }

        public void SendEmail(SendMailDto mailDto)
        {
            var email = new MimeMessage();

            email.From.Add(MailboxAddress.Parse(_configuration.GetSection("EmailSettings:EmailUsername").Value!));
            email.To.Add(MailboxAddress.Parse(mailDto.To));
            email.Subject = mailDto.Subject;
            email.Body = new TextPart(MimeKit.Text.TextFormat.Html) { Text = mailDto.Body };
            
            using var smtp = new MailKit.Net.Smtp.SmtpClient();
            smtp.Connect(_configuration.GetSection("EmailSettings:EmailHost").Value!, 587, MailKit.Security.SecureSocketOptions.StartTls);
            smtp.Authenticate(_configuration.GetSection("EmailSettings:EmailUsername").Value!, _configuration.GetSection("EmailSettings:EmailPassword").Value!);
            smtp.Send(email);
            smtp.Disconnect(true);
        }

        
    }
}
