using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace BlogMVC.Services;

public class SmtpEmailSender : IAppEmailSender
{
    private readonly EmailSettings _settings;

    public SmtpEmailSender(
        IOptions<EmailSettings> options)
    {
        _settings = options.Value;
    }

    public async Task SendEmailAsync(
        string toEmail,
        string subject,
        string htmlMessage,
        CancellationToken cancellationToken = default)
    {
        // SMTP ayarlarını kontrol et
        if (string.IsNullOrWhiteSpace(_settings.Host) ||
            string.IsNullOrWhiteSpace(_settings.UserName) ||
            string.IsNullOrWhiteSpace(_settings.Password) ||
            string.IsNullOrWhiteSpace(_settings.FromEmail))
        {
            throw new InvalidOperationException(
                "SMTP ayarları eksik. User Secrets yapılandırmasını kontrol edin."
            );
        }

        // E-posta mesajını oluştur
        var message = new MimeMessage();

        // Gönderen
        message.From.Add(
            new MailboxAddress(
                _settings.FromName,
                _settings.FromEmail
            )
        );

        // Alıcı
        message.To.Add(
            MailboxAddress.Parse(toEmail)
        );

        // Konu
        message.Subject = subject;

        // HTML içeriği
        message.Body = new BodyBuilder
        {
            HtmlBody = htmlMessage
        }.ToMessageBody();

        // SMTP bağlantısı
        using var client = new SmtpClient();

        var securityOption = _settings.UseSslOnConnect
            ? SecureSocketOptions.SslOnConnect
            : SecureSocketOptions.StartTls;
        
        try
        {
            // Sunucuya güvenli bağlantı kur
            await client.ConnectAsync(
                _settings.Host,
                _settings.Port,
                securityOption,
                cancellationToken
            );

            // SMTP kimlik doğrulaması
            await client.AuthenticateAsync(
                _settings.UserName,
                _settings.Password,
                cancellationToken
            );

            // E-postayı gönder
            await client.SendAsync(
                message,
                cancellationToken
            );
        }
        finally
        {
            // Bağlantıyı güvenli şekilde kapat
            if (client.IsConnected)
            {
                await client.DisconnectAsync(
                    true,
                    CancellationToken.None
                );
            }
        }
    }
}