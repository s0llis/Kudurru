using AutoMapper;
using Kudurru.BLL.DTOs.Identity;
using Kudurru.BLL.DTOs.Sites;
using Kudurru.DAL.Entities.Identity;
using Kudurru.DAL.Entities.Sites;

namespace Kudurru.BLL;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<User, UserResponse>();

        CreateMap<Site, SiteResponse>()
            .ForMember(d => d.HealthStatus, o => o.MapFrom(s => s.SiteHealth.Status));
        
        CreateMap<SiteHealth, SiteHealthResponse>();
        CreateMap<SiteOffer, SiteOfferResponse>();
    }
}