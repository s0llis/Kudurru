namespace Kudurru.DAL.Entities;

public abstract class BaseEntity<T> where T : struct 
{
    public T Id { get; protected set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    
    protected BaseEntity() {}
}