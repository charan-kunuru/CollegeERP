using CollegeERP.Application.Email.DTOs;
using CollegeERP.Application.Email.Interfaces;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;

namespace CollegeERP.Infrastructure.Email;

public class EmailService : IEmailService
{
    private readonly EmailSettings _settings;

    public EmailService(IOptions<EmailSettings> options)
    {
        _settings = options.Value;
    }

    public async Task SendEmailAsync(EmailRequestDto request)
    {
        using var message = new MailMessage();

        message.From = new MailAddress(
            _settings.UserName,
            _settings.DisplayName);

        message.To.Add(request.To);

        message.Subject = request.Subject;

        message.Body = request.Body;

        message.IsBodyHtml = request.IsHtml;

        using var smtp = new SmtpClient(
            _settings.Host,
            _settings.Port);

        smtp.Credentials = new NetworkCredential(
            _settings.UserName,
            _settings.Password);

        smtp.EnableSsl = _settings.EnableSsl;

        await smtp.SendMailAsync(message);
    }
}