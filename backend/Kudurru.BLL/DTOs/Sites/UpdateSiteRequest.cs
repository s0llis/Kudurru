namespace Kudurru.BLL.DTOs.Sites;

public record UpdateSiteRequest(
    string? Url,
    string? Niche,
    string? Country
    );