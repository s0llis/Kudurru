namespace Kudurru.BLL.DTOs.Sites;

public record UpdateSiteRequest(
    string? Host,
    string? Niche,
    string? Country
    );