namespace Kudurru.DAL.Interfaces;

public interface IUnitOfWork
{
    ISiteRepository SiteRepository { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}