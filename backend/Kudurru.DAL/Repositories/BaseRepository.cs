using System.Linq.Expressions;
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
        protected AppDbContext Context { get; } = context;
        protected DbSet<TEntity> DbSet { get; } = context.Set<TEntity>();
    
    public void Add(TEntity entity)
    {
        DbSet.Add(entity);
    }

    public void Remove(TEntity entity)
    {
        DbSet.Remove(entity);
    }

    public async Task<TEntity?> GetByIdAsync(TId id, CancellationToken cancellationToken)
    {
        return await DbSet.FirstOrDefaultAsync(t => t.Id.Equals(id), cancellationToken);
    }

    public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await DbSet
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> IsExistsAsync(Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken)
    {
        return await DbSet.AnyAsync(predicate, cancellationToken);
    }
}