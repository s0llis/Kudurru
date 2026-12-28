namespace Kudurru.BLL.DTOs.Sites;

public record CreateSiteRequest(
    string Host,
    string? Niche,
    string? Country
    ); 