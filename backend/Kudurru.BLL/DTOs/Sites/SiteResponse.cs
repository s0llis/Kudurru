namespace Kudurru.BLL.DTOs.Sites;

public record SiteResponse(
    int Id,
    DateTimeOffset CreatedAt,
    string Host,
    string? Niche,
    string? Country,
    string HealthStatus,
    int SheetId
    );