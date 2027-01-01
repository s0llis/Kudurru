using AutoMapper;
using Kudurru.BLL.DTOs.Identity;
using Kudurru.BLL.DTOs.Sites;
using Kudurru.BLL.DTOs.Tables;
using Kudurru.DAL.Entities.Identity;
using Kudurru.DAL.Entities.Sites;
using Kudurru.DAL.Entities.Tables;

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

        CreateMap<Table, TableResponse>();
        CreateMap<Table, TableSummaryResponse>();
        CreateMap<Sheet, SheetResponse>();
    }
}