namespace PalidArt.Admin.BL.Services.Abstracts.External;

public interface IEmailService
{
    Task SendAsync(string recipientEmail, string subject, string htmlBody);
}
