namespace KelimeAvcisi.DataAccess.Repositories;

/// <summary>
/// Çoklu veritabanı işlemlerini tek bir atomik transaction altında yürütmek için Unit of Work sözleşmesi.
/// </summary>
public interface IUnitOfWork
{
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
