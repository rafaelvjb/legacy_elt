namespace FinanceHub.Modules.Core.Data.UnitOfWork;

public interface IAsyncTransaction : IAsyncDisposable
{
    Task CommitAsync(CancellationToken cancellationToken = default);
    Task RollbackAsync(CancellationToken cancellationToken = default);
}
