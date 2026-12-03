namespace BlogMVC.Services;

public interface IAccountEmailService
{
    // İlk kayıt sırasında doğrulama e-postası
    Task SendRegistrationConfirmationAsync(
        string toEmail,
        string confirmationUrl,
        CancellationToken cancellationToken = default
    );

    // Yeniden doğrulama e-postası
    Task SendResendConfirmationAsync(
        string toEmail,
        string confirmationUrl,
        CancellationToken cancellationToken = default
    );

    // Şifre sıfırlama e-postası
    Task SendPasswordResetAsync(
        string toEmail,
        string resetUrl,
        CancellationToken cancellationToken = default
    );
}