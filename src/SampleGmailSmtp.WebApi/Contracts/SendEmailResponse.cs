namespace SampleGmailSmtp.WebApi.Contracts;

public sealed record SendEmailResponse(bool Success, string? Error);
