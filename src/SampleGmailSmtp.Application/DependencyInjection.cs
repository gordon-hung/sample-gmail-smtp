using SampleGmailSmtp.Application.SendEmail;
using Microsoft.Extensions.DependencyInjection;

namespace SampleGmailSmtp.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<SendEmailCommandHandler>();
        return services;
    }
}
