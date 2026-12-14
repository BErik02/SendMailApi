using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using SendMailApi.Models;
using SendMailApi.Models.Dtos;
using SendMailApi.Services.Interfaces;

namespace SendMailApi.Services
{
    public class Send : ISend
    {
        private readonly IConfiguration _configuration;
        private readonly SendmailContext _context;

        public Send(IConfiguration configuration, SendmailContext context)
        {
            _configuration = configuration;
            _context = context;
        }

        public async Task SendEmail(SendMailDto mailDto)
        {
            var email = new MimeMessage();

            email.From.Add(MailboxAddress.Parse(_configuration.GetSection("EmailSettings:EmailUsername").Value!));
            email.To.Add(MailboxAddress.Parse(mailDto.To));
            email.Subject = mailDto.Subject;
            email.Body = new TextPart(MimeKit.Text.TextFormat.Html) { Text = mailDto.Body };

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(_configuration.GetSection("EmailSettings:EmailHost").Value!, 587, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(_configuration.GetSection("EmailSettings:EmailUsername").Value!, _configuration.GetSection("EmailSettings:EmailPassword").Value!);
            await smtp.SendAsync(new MailKit.SendRequest(email));
            await smtp.DisconnectAsync(true);

            _context.Emails.Add(new Email
            {
                Id = Guid.NewGuid(),
                To = mailDto.To,
                Subject = mailDto.Subject,
                Body = mailDto.Body,
                RegTime = DateTime.Now
            });
            await _context.SaveChangesAsync();
        }
    }
}
