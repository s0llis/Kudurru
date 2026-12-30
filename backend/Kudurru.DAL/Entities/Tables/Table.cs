using Kudurru.DAL.Entities.Identity;

namespace Kudurru.DAL.Entities.Tables;

public class Table : BaseEntity<int>
{
    public string Name { get; private set; } = null!;
    public Guid OwnerId { get; private set; }
    public User Owner { get; private set; } = null!;
    
    internal Table() {}

    public Table(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        name = name.Trim();

        if (name.Length > 100)
            throw new ArgumentException("Name shouldn't exceed 100 characters long", nameof(name));
    }
}