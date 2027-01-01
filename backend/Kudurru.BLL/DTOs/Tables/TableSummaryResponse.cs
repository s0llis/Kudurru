namespace Kudurru.BLL.DTOs.Tables;

public record TableSummaryResponse(
    int Id,
    DateTimeOffset CreatedAt,
    string Name
    );