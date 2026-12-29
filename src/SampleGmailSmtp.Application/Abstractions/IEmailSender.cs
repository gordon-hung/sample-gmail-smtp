using SampleGmailSmtp.Domain.EmailMessages;

namespace SampleGmailSmtp.Application.Abstractions;

public interface IEmailSender
{
    Task SendAsync(EmailMessage message, CancellationToken cancellationToken);
}
