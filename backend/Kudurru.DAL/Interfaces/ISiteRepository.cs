using Kudurru.DAL.Entities.Sites;

namespace Kudurru.DAL.Interfaces;

public interface ISiteRepository : IBaseRepository<Site, int>
{
    Task<SiteHealth?> GetSiteHealthBySiteId(int siteId, CancellationToken cancellationToken = default);
    Task<IEnumerable<SiteOffer>> GetSiteOffersBySiteId(int siteId, CancellationToken cancellationToken = default);
}