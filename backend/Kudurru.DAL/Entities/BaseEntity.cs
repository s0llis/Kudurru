namespace Kudurru.DAL.Entities;

public abstract class BaseEntity<TId> where TId : struct 
{
    public TId Id { get; protected set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    
    protected BaseEntity() {}
}