namespace Kudurru.BLL.DTOs.Sites;

public record SiteOfferResponse(
    int Id,
    DateTimeOffset CreatedAt,
    int SiteId,
    int Price,
    int Currency, 
    int Source
    );