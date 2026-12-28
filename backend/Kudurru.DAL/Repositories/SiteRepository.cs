using Kudurru.DAL.Entities.Sites;
using Kudurru.DAL.Interfaces;
using Kudurru.DAL.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Kudurru.DAL.Repositories;

internal class SiteRepository(AppDbContext context) : BaseRepository<Site, int>(context), ISiteRepository
{
    public async Task<SiteHealth?> GetSiteHealthBySiteId(int siteId, 
        CancellationToken cancellationToken = default)
    {
        return await Context.SiteHealths.FirstOrDefaultAsync(sh => sh.SiteId == siteId, cancellationToken);
    }

    public async Task<IEnumerable<SiteOffer>> GetSiteOffersBySiteId(int siteId,
        CancellationToken cancellationToken = default)
    {
        return await Context.SiteOffers
            .Where(so => so.SiteId == siteId)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
}