namespace Project.Application.Interfaces;

public interface IEmailService
{
    Task<bool> SendConfirmationEmailAsync(string toEmail, string confirmationLink);
    Task<bool> SendPasswordResetEmailAsync(string toEmail, string resetLink);
}
