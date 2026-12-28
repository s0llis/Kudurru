namespace Kudurru.DAL.Interfaces;

public interface IUnitOfWork
{
    ISiteRepository SiteRepository { get; }
    IUserRepository UserRepository { get; }
    IRefreshTokenRepository RefreshTokenRepository { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}