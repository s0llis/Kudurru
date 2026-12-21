namespace Kudurru.DAL.Entities;

public class Site
{
    public int Id { get; private set; }
    public string Url { get; private set; } = null!; 
    public string? Niche { get; private set; }
    public string? Country { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;
    
    protected Site() {}

    public Site(string url, string niche, string country)
    {
        Url = url;
        Niche = niche;
        Country = country;
    }
}