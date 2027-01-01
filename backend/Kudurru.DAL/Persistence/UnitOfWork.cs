using Kudurru.DAL.Interfaces;
using Kudurru.DAL.Repositories;

namespace Kudurru.DAL.Persistence;

internal class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    public ISiteRepository SiteRepository { get; } = new SiteRepository(context);
    public IUserRepository UserRepository { get; } = new UserRepository(context);
    public IRefreshTokenRepository RefreshTokenRepository { get; } = new RefreshTokenRepository(context);
    public ITableRepository TableRepository { get; } = new TableRepository(context);
    
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken) 
        => await context.SaveChangesAsync(cancellationToken);
}