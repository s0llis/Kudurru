using Kudurru.DAL.Entities;

namespace Kudurru.DAL.Interfaces;

public interface ISiteRepository
{
    void Add(Site site);
    void Update(Site site);
    void Delete(int siteId);
    Task<Site> GetByIdAsync(int siteId);
    Task<IEnumerable<Site>> GetAllAsync();
}