using Kudurru.DAL.Entities.Tables;
using Kudurru.DAL.Interfaces;
using Kudurru.DAL.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Kudurru.DAL.Repositories;

internal class TableRepository(AppDbContext context) : BaseRepository<Table, int>(context), ITableRepository
{
    public async Task<Table?> GetTableWithSheetsAsync(int tableId, CancellationToken cancellationToken)
    {
        return await DbSet
            .AsNoTracking()
            .Include(t => t.Sheets)
            .FirstOrDefaultAsync(t => t.Id == tableId, cancellationToken);

    }
}