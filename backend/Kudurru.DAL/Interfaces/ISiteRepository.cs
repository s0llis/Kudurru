using Kudurru.DAL.Entities.Sites;

namespace Kudurru.DAL.Interfaces;

public interface ISiteRepository
{
    void Add(Site site);
    void Remove(Site site);
    Task<Site?> GetByIdAsync(int siteId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Site>> GetAllAsync(CancellationToken cancellationToken = default);
}