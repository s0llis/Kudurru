using Kudurru.DAL.Entities.Tables;

namespace Kudurru.DAL.Interfaces;

public interface ITableRepository : IBaseRepository<Table, int>
{
    Task<IEnumerable<Sheet>> GetSheetsByTableId(int tableId, CancellationToken cancellationToken = default);
}