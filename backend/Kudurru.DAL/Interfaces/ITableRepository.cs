using Kudurru.DAL.Entities.Tables;

namespace Kudurru.DAL.Interfaces;

public interface ITableRepository : IBaseRepository<Table, int>
{
    Task<Table?> GetTableWithSheetsAsync(int tableId, CancellationToken cancellationToken = default);
}