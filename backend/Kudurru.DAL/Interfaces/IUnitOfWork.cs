namespace Kudurru.DAL.Interfaces;

public interface IUnitOfWork
{
    ISiteRepository SiteRepository { get; }
    IUserRepository UserRepository { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}