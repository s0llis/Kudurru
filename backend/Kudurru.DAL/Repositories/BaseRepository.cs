using Kudurru.DAL.Entities;
using Kudurru.DAL.Entities.Sites;
using Kudurru.DAL.Interfaces;
using Kudurru.DAL.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Kudurru.DAL.Repositories;

internal class BaseRepository<TEntity, TId>(AppDbContext context) : IBaseRepository<TEntity, TId> 
    where TEntity : BaseEntity<TId>
    where TId : struct
{
    protected readonly DbSet<TEntity> DbSet = context.Set<TEntity>();
    
    public void Add(TEntity entity)
    {
        DbSet.Add(entity);
    }

    public void Remove(TEntity entity)
    {
        DbSet.Remove(entity);
    }

    public virtual async Task<TEntity?> GetByIdAsync(TId id, CancellationToken cancellationToken)
    {
        return await DbSet.FirstOrDefaultAsync(t => t.Id.Equals(id), cancellationToken);
    }

    public virtual async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await DbSet
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
}