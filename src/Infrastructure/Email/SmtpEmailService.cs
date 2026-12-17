
using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using SpaceReservationSystem.API.Abstractions.Email;

namespace SpaceReservationSystem.Infrastructure.Mail;
public class SmtpEmailService : IEmailService
{
    private readonly SmtpSettings _settings;

    public SmtpEmailService(IOptions<SmtpSettings> settings)
    {
        _settings = settings.Value;
    }

    // Envío de correos sin archivos adjuntos
    public Task SendEmailAsync(
        string toEmail,
        string subject,
        string body,
        CancellationToken ct = default)
    {
        return SendEmailAsync(
            toEmail,
            subject,
            body,
            Array.Empty<EmailAttachment>(),
            ct
        );
    }

    // Envío de correos HTML con archivos
    public async Task SendEmailAsync(
        string toEmail,
        string subject,
        string body,
        IReadOnlyCollection<EmailAttachment> attachments,
        CancellationToken ct = default)
    {
        using var client = new SmtpClient(_settings.Host, _settings.Port)
        {
            Credentials = new NetworkCredential(_settings.Username, _settings.Password),
            EnableSsl = true
        };

        using var message = new MailMessage
        {
            From = new MailAddress(_settings.FromEmail, _settings.FromName),
            Subject = subject,
            Body = body,
            IsBodyHtml = true
        };

        // Si hay correo de pruebas, todo llega ahí; si no, al usuario real
        var recipient = string.IsNullOrWhiteSpace(_settings.TestRecipient)
            ? toEmail
            : _settings.TestRecipient;

        message.To.Add(recipient);

        foreach (var file in attachments)
        {
            var stream = new MemoryStream(file.Content);
            message.Attachments.Add(new Attachment(stream, file.FileName, file.ContentType));
        }

        await client.SendMailAsync(message, ct);
    }
}

