using Kudurru.DAL.Entities.Identity;
using Kudurru.DAL.Interfaces;
using Kudurru.DAL.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Kudurru.DAL.Repositories;

internal class RefreshTokenRepository(AppDbContext context) : IRefreshTokenRepository
{
    private readonly DbSet<RefreshToken> _dbSet = context.Set<RefreshToken>();

    public void Add(RefreshToken refreshToken)
    {
        _dbSet.Add(refreshToken);
    }

    public async Task<RefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken)
    {
        return await _dbSet.FirstOrDefaultAsync(r => r.TokenHash == tokenHash, cancellationToken);
    }
}