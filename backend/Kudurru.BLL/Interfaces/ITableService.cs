using Kudurru.BLL.DTOs.Tables;

namespace Kudurru.BLL.Interfaces;

public interface ITableService
{
    Task<TableSummaryResponse> CreateAsync(CreateTableRequest request, CancellationToken cancellationToken);
    Task<TableSummaryResponse> UpdateAsync(UpdateTableRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(int tableId, CancellationToken cancellationToken);
    Task<TableSummaryResponse> GetByIdAsync(int tableId, CancellationToken cancellationToken);
    Task<IEnumerable<TableSummaryResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<TableResponse> GetTableWithSheetsAsync(int tableId, CancellationToken cancellationToken);
}