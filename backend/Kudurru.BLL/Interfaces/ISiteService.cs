using Kudurru.BLL.DTOs.Sites;

namespace Kudurru.BLL.Interfaces;

public interface ISiteService
{
    Task<SiteResponse> CreateAsync(CreateSiteRequest request, CancellationToken cancellationToken);
    Task<SiteResponse> UpdateAsync(int siteId, UpdateSiteRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(int siteId, CancellationToken cancellationToken);
    Task<SiteResponse> GetByIdAsync(int siteId, CancellationToken cancellationToken);
    Task<SiteHealthResponse> GetSiteHealthBySiteIdAsync(int siteId, CancellationToken cancellationToken);
    Task<IEnumerable<SiteOfferResponse>> GetSiteOffersBySiteIdAsync(int siteId, CancellationToken cancellationToken);
    Task<IEnumerable<SiteResponse>> GetAllAsync(CancellationToken cancellationToken);
}