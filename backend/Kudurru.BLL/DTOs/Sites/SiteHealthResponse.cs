namespace Kudurru.BLL.DTOs.Sites;

public record SiteHealthResponse(
    int Id,
    DateTimeOffset CreatedAt,
    int SiteId,
    string Status,
    string? PreviousStatus,
    int? ErrorCount,
    DateTimeOffset? NextCheckAt
    );