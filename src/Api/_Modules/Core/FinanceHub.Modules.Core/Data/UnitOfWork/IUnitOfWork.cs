using FinanceHub.Modules.Core.Data.Repository;

namespace FinanceHub.Modules.Core.Data.UnitOfWork;

public interface IUnitOfWork : IAsyncDisposable
{
    IRepository<TEntity> Repository<TEntity>() where TEntity : class;
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task<IAsyncTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
}
