using CVParser.Infrastructure.Database.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace CVParser.Infrastructure.Database;

/// <summary>
/// Applies pending EF Core migrations once during host startup.
/// Registered before other hosted services so the schema is ready before workers begin.
/// Note: if running multiple instances concurrently, wrap migration execution in a shared
/// distributed lock (e.g. Redis) or move migrations to CI/CD so replicas don't race.
/// </summary>
public sealed class DatabaseMigrationHostedService(IServiceScopeFactory scopeFactory) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<DataBaseContext>();

        await dbContext.Database.MigrateAsync(cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
