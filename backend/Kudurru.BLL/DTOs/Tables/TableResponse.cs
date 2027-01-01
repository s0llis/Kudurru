namespace Kudurru.BLL.DTOs.Tables;

public record TableResponse(
    int Id,
    DateTimeOffset CreatedAt,
    string Name,
    IReadOnlyList<SheetResponse> Sheets
    );