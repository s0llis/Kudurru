namespace Kudurru.BLL.DTOs.Sites;

public record SiteResponse(
    int Id,
    DateTimeOffset CreatedAt,
    string Url,
    string? Niche,
    string? Country,
    string HealthStatus
    );