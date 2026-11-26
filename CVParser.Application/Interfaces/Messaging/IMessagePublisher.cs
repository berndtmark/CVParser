namespace CVParser.Application.Interfaces.Messaging;

public interface IMessagePublisher
{
    Task PublishAsync<T>(T message, string? routingKey = null, CancellationToken cancellationToken = default) where T : class;
}
