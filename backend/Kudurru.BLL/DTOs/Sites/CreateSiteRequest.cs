namespace Kudurru.BLL.DTOs.Sites;

public record CreateSiteRequest(
    string Host,
    int SheetId,
    string? Niche,
    string? Country
    ); 