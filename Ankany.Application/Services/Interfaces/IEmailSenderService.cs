// Ankany.Application/Services/Interfaces/IEmailSenderService.cs
namespace Ankany.Application.Services.Interfaces;

public interface IEmailSenderService
{
    Task SendEmailAsync(string to, string subject, string htmlBody);
}