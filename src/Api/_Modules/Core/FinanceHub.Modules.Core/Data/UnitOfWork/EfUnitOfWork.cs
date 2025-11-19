using FinanceHub.Modules.Core.Data.Repository;
using Microsoft.EntityFrameworkCore;

namespace FinanceHub.Modules.Core.Data.UnitOfWork;

public class EfUnitOfWork<TContext>(TContext context) : IUnitOfWork where TContext : DbContext
{
    private readonly Dictionary<Type, object> _repositories = new();

    public IRepository<TEntity> Repository<TEntity>() where TEntity : class
    {
        if (_repositories.TryGetValue(typeof(TEntity), out var repo))
        {
            return (IRepository<TEntity>)repo;
        }

        var repositoryInstance = new EfRepository<TEntity>(context);
        _repositories.Add(typeof(TEntity), repositoryInstance);
        return repositoryInstance;
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => context.SaveChangesAsync(cancellationToken);

    public async Task<IAsyncTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        return new EfTransaction(transaction);
    }

    public ValueTask DisposeAsync()
    {
        _repositories.Clear();
        return context.DisposeAsync();
    }
}
