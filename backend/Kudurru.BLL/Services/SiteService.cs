using AutoMapper;
using Kudurru.BLL.DTOs.Sites;
using Kudurru.BLL.Exceptions;
using Kudurru.BLL.Interfaces;
using Kudurru.DAL.Entities.Sites;
using Kudurru.DAL.Interfaces;

namespace Kudurru.BLL.Services;

internal class SiteService(
    IUnitOfWork unitOfWork,
    IMapper mapper) : ISiteService
{
    public async Task<SiteResponse> CreateAsync(
        CreateSiteRequest request, CancellationToken cancellationToken)
    {
        if (await unitOfWork.SiteRepository.IsExistsAsync(s => s.Host == request.Host, cancellationToken))
            throw new ConflictException($"Site with {request.Host} host already exists.");

        if (!await unitOfWork.TableRepository.IsExistsAsync(
                t => t.Sheets.Any(sh => sh.Id == request.SheetId), cancellationToken))
            throw new NotFoundException($"Sheet with id {request.SheetId} not found.");
        
        var site = new Site(
            request.Host,
            request.SheetId,
            request.Niche,
            request.Country
            );
        
        unitOfWork.SiteRepository.Add(site);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return mapper.Map<SiteResponse>(site);
    }

    public async Task<SiteResponse> UpdateAsync(
        int siteId, UpdateSiteRequest request, CancellationToken cancellationToken)
    {
        if (await unitOfWork.SiteRepository.IsExistsAsync(s => s.Host == request.Host && s.Id != siteId, cancellationToken))
            throw new ConflictException($"Site with {request.Host} host already exists.");
        
        var site = await unitOfWork.SiteRepository.GetByIdAsync(siteId, cancellationToken)
            ?? throw new NotFoundException($"Site with {siteId} id not found.");
        
        if(request.Host != null)
            site.UpdateHost(request.Host);
        
        if(request.Niche != null)
            site.UpdateNiche(request.Niche);
        
        if(request.Country != null)
            site.UpdateCountry(request.Country);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return mapper.Map<SiteResponse>(site);
    }

    public async Task DeleteAsync(int siteId, CancellationToken cancellationToken)
    {
        var site = await unitOfWork.SiteRepository.GetByIdAsync(siteId, cancellationToken)
                   ?? throw new NotFoundException($"Site with {siteId} id not found.");
        
        unitOfWork.SiteRepository.Remove(site);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<SiteResponse> GetByIdAsync(int siteId, CancellationToken cancellationToken)
    {
        var site = await unitOfWork.SiteRepository.GetByIdAsync(siteId, cancellationToken)
                   ?? throw new NotFoundException($"Site with {siteId} id not found.");

        return mapper.Map<SiteResponse>(site);
    }
    
    public async Task<SiteHealthResponse> GetSiteHealthBySiteIdAsync(
        int siteId, CancellationToken cancellationToken)
    {
        var siteHealth = await unitOfWork.SiteRepository.GetSiteHealthBySiteId(siteId, cancellationToken)
                         ?? throw new NotFoundException($"Site Health by {siteId} siteId not found.");
        
        return mapper.Map<SiteHealthResponse>(siteHealth);
    }

    public async Task<IEnumerable<SiteOfferResponse>> GetSiteOffersBySiteIdAsync(
        int siteId, CancellationToken cancellationToken)
    {
        return mapper.Map<IEnumerable<SiteOfferResponse>>(
            await unitOfWork.SiteRepository.GetSiteOffersBySiteId(siteId, cancellationToken));
    }
    
    public async Task<IEnumerable<SiteResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        return mapper.Map<IEnumerable<SiteResponse>>(await unitOfWork.SiteRepository.GetAllAsync(cancellationToken));
    }
}