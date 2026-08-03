using CollegeERP.Application.Email.DTOs;

namespace CollegeERP.Application.Email.Interfaces;

public interface IEmailService
{
    Task SendEmailAsync(EmailRequestDto request);
}