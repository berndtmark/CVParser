using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CVParser.Infrastructure.Messaging;

public static class ServicesConfiguration
{
    public static IServiceCollection ConfigureInfrastructureMessagingServices(this IServiceCollection services, IConfiguration configuration)
    {
        return services;
    }
}
