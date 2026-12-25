using Kudurru.DAL.Entities.Sites;
using Kudurru.DAL.Interfaces;
using Kudurru.DAL.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Kudurru.DAL.Repositories;

internal class SiteRepository(AppDbContext context) : BaseRepository<Site, int>(context), ISiteRepository
{
    public override async Task<Site?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await DbSet
            .Include(s => s.SiteHealth)
            .Include(s => s.SiteOffers)
            .AsSplitQuery()
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public override async Task<IEnumerable<Site>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await DbSet
            .Include(s => s.SiteHealth)
            .Include(s => s.SiteOffers)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);
    }
}