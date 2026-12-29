namespace SampleGmailSmtp.WebApi.Contracts;

public sealed record SendEmailRequest(string To, string Subject, string Body);
