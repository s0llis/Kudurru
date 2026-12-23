using Kudurru.DAL.Entities.Sites;
using Kudurru.DAL.Interfaces;
using Kudurru.DAL.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Kudurru.DAL.Repositories;

internal class SiteRepository(AppDbContext context) : ISiteRepository
{
    private readonly DbSet<Site> _dbSet = context.Set<Site>();
    
    public void Add(Site site)
    {
        _dbSet.Add(site);
    }

    public void Remove(Site site)
    {
        _dbSet.Remove(site);
    }

    public async Task<Site?> GetByIdAsync(int siteId, CancellationToken cancellationToken)
    {
        return await _dbSet
            .Include(s => s.SiteHealth)
            .FirstOrDefaultAsync(s => s.Id == siteId, cancellationToken);
    }

    public async Task<IEnumerable<Site>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(s => s.SiteHealth)
            .ToListAsync(cancellationToken);
    }
}