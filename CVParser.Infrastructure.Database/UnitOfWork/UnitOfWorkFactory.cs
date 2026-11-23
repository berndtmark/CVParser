using CVParser.Application.Interfaces.UnitOfWork;
using CVParser.Infrastructure.Database.Context;
using Microsoft.EntityFrameworkCore;

namespace CVParser.Infrastructure.Database.UnitOfWork;

public sealed class UnitOfWorkFactory(IDbContextFactory<DataBaseContext> contextFactory) : IUnitOfWorkFactory
{
    public IUnitOfWork Create() => new UnitOfWork(contextFactory.CreateDbContext());
}

