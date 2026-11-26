using CVParser.Application.Interfaces.UnitOfWork;
using CVParser.Infrastructure.Database.Context;
using CVParser.Infrastructure.Database.Interceptors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CVParser.Infrastructure.Database;

public static class ServicesConfiguration
{
    /// <summary>Name of the database resource in the Aspire AppHost.</summary>
    public const string ConnectionName = "cvparser-db";

    public static IServiceCollection ConfigureInfrastructureDatabaseServices(this IServiceCollection services, IConfiguration configuration)
    {
        var dbConnectionString = configuration.GetConnectionString(ConnectionName)?.Trim() is { Length: > 0 } cs
            ? cs
            : throw new InvalidOperationException($"{ConnectionName} connection string not found.");

        services.AddSingleton<AuditInterceptor>();
        services.AddDbContextFactory<DataBaseContext>((sp, optionsBuilder) =>
            optionsBuilder
                .UseNpgsql(dbConnectionString)
                .AddInterceptors(sp.GetRequiredService<AuditInterceptor>()));

        services.AddScoped<IUnitOfWork, UnitOfWork.UnitOfWork>();
        services.AddSingleton<IUnitOfWorkFactory, UnitOfWork.UnitOfWorkFactory>();
        services.AddHostedService<DatabaseMigrationHostedService>();

        return services;
    }
}
