using Kudurru.DAL.Entities;

namespace Kudurru.DAL.Interfaces;

public interface IBaseRepository<TEntity, TId> 
    where TEntity : BaseEntity<TId>
    where TId : struct
{
    void Add(TEntity entity);
    void Remove(TEntity entity);
    Task<TEntity?> GetByIdAsync(TId id, CancellationToken cancellationToken = default);
    Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);
}