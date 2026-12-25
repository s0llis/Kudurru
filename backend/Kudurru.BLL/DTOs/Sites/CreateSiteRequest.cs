namespace Kudurru.BLL.DTOs.Sites;

public record CreateSiteRequest(
    string Url,
    string? Niche,
    string? Country
    ); 