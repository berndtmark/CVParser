using CVParser.Application.Interfaces.Messaging;
using CVParser.Infrastructure.Messaging.Consumers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CVParser.Infrastructure.Messaging;

public static class ServicesConfiguration
{
    /// <summary>Name of the RabbitMQ resource in the Aspire AppHost.</summary>
    public const string ConnectionName = "rabbitmq";

    public static IServiceCollection ConfigureInfrastructureMessagingServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(ConnectionName)?.Trim() is { Length: > 0 } cs
            ? cs
            : throw new InvalidOperationException($"{ConnectionName} connection string not found.");

        services.AddSingleton(_ => new RabbitMqConnection(connectionString));
        services.AddSingleton<IMessagePublisher, RabbitMqPublisher>();
        services.AddHostedService<StageProgressConsumer>();

        return services;
    }
}
