namespace NiceCoffee.Services.Interfaces;

/// <summary>
/// Sends transactional emails (password reset, email confirmation).
/// </summary>
public interface IEmailService
{
    Task SendEmailAsync(string toEmail, string subject, string htmlBody);
}
