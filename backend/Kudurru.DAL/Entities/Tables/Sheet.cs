using Kudurru.DAL.Entities.Sites;

namespace Kudurru.DAL.Entities.Tables;

public class Sheet : BaseEntity<int>
{
    public string Name { get; private set; } = null!;
    public int TableId { get; private set; }
    public Table Table { get; private set; } = null!;
    public ICollection<Site> Sites { get; private set; } = [];
    
    internal Sheet() {}
    
    public Sheet(string name, int tableId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        name = name.Trim();

        if (name.Length > 100)
            throw new ArgumentException("Name shouldn't exceed 100 characters long", nameof(name));

        Name = name;
        TableId = tableId;
    }
}