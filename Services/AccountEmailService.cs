using System.Text.Encodings.Web;

namespace BlogMVC.Services;

public class AccountEmailService : IAccountEmailService
{
    private readonly IAppEmailSender _emailSender;

    public AccountEmailService(IAppEmailSender emailSender)
    {
        _emailSender = emailSender;
    }

    // İlk kayıt sırasında e-posta doğrulama
    public Task SendRegistrationConfirmationAsync(
        string toEmail,
        string confirmationUrl,
        CancellationToken cancellationToken = default)
    {
        var message = CreateEmailMessage(
            "BlogMVC'ye Hoş Geldiniz!",
            "Üyeliğinizi tamamlamak için e-posta adresinizi doğrulayın.",
            "E-posta Adresimi Doğrula",
            confirmationUrl,
            "Bu işlemi siz başlatmadıysanız bu e-postayı dikkate almayabilirsiniz."
        );

        return _emailSender.SendEmailAsync(
            toEmail,
            "BlogMVC - E-posta Doğrulama",
            message,
            cancellationToken
        );
    }

    // E-posta doğrulamasını yeniden gönder
    public Task SendResendConfirmationAsync(
        string toEmail,
        string confirmationUrl,
        CancellationToken cancellationToken = default)
    {
        var message = CreateEmailMessage(
            "BlogMVC E-posta Doğrulama",
            "Yeni doğrulama bağlantınızı kullanabilirsiniz.",
            "E-posta Adresimi Doğrula",
            confirmationUrl
        );

        return _emailSender.SendEmailAsync(
            toEmail,
            "BlogMVC - Yeni E-posta Doğrulama Bağlantısı",
            message,
            cancellationToken
        );
    }

    // Şifre sıfırlama e-postası
    public Task SendPasswordResetAsync(
        string toEmail,
        string resetUrl,
        CancellationToken cancellationToken = default)
    {
        var message = CreateEmailMessage(
            "BlogMVC - Şifre Sıfırlama",
            "Şifrenizi sıfırlamak için aşağıdaki bağlantıyı kullanabilirsiniz.",
            "Şifremi Sıfırla",
            resetUrl,
            "Bu isteği siz yapmadıysanız bu e-postayı dikkate almayabilirsiniz."
        );

        return _emailSender.SendEmailAsync(
            toEmail,
            "BlogMVC - Şifre Sıfırlama",
            message,
            cancellationToken
        );
    }

    // Ortak e-posta HTML şablonu
    private static string CreateEmailMessage(
        string title,
        string description,
        string buttonText,
        string actionUrl,
        string? additionalMessage = null)
    {
        var safeTitle = HtmlEncoder.Default.Encode(title);

        var safeDescription = HtmlEncoder.Default.Encode(description);

        var safeButtonText = HtmlEncoder.Default.Encode(buttonText);

        var safeUrl = HtmlEncoder.Default.Encode(actionUrl);

        var additionalHtml = string.IsNullOrWhiteSpace(additionalMessage)
            ? string.Empty
            : $"<p>{HtmlEncoder.Default.Encode(additionalMessage)}</p>";
        
        return $$"""
            <div style="font-family: Arial, sans-serif;">
                <h2>{{safeTitle}}</h2>

                <p>{{safeDescription}}</p>

                <p>
                    <a href="{{safeUrl}}"
                       style="background-color:#0d6efd;
                              color:white;
                              padding:12px 20px;
                              text-decoration:none;
                              border-radius:6px;">
                        {{safeButtonText}}
                    </a>
                </p>

                {{additionalHtml}}

                <p>BlogMVC Ekibi</p>
            </div>
            """;
    }
}