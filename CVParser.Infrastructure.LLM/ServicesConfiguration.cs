using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CVParser.Infrastructure.LLM;

public static class ServicesConfiguration
{
    public static IServiceCollection ConfigureInfrastructureLlmServices(this IServiceCollection services, IConfiguration configuration)
    {
        return services;
    }
}
