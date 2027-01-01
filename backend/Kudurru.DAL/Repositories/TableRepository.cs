using Kudurru.DAL.Entities.Tables;
using Kudurru.DAL.Interfaces;
using Kudurru.DAL.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Kudurru.DAL.Repositories;

internal class TableRepository(AppDbContext context) : BaseRepository<Table, int>(context), ITableRepository
{
    public async Task<IEnumerable<Sheet>> GetSheetsByTableId(int tableId, CancellationToken cancellationToken)
    {
        return await Context.Sheets
            .AsNoTracking()
            .Where(sh => sh.TableId == tableId)
            .ToListAsync(cancellationToken);
    }
}