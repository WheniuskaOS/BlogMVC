namespace BlogMVC.Services;

public interface IAppEmailSender
{
    Task SendEmailAsync(
        string toEmail,
        string subject,
        string htmlMessage,
        CancellationToken cancellationToken = default
    );
}