namespace Kudurru.DAL.Entities;

public class Site
{
    public int Id { get; private set; }
    public string Url { get; private set; } = null!;
    public string? Niche { get; private set; }
    public string? Country { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;
    public SiteHealth SiteHealth { get; private set; } = null!;
    
    protected Site() {}

    public Site(string url, SiteHealth siteHealth, string? niche = null, string? country = null)
    {
        if (string.IsNullOrWhiteSpace(url))
            throw new ArgumentException("URL is required.", nameof(url));
        
        Url = url.Trim();
        SiteHealth = siteHealth;
        Niche = string.IsNullOrWhiteSpace(niche) ? null : niche.Trim();
        Country = string.IsNullOrWhiteSpace(country) ? null : country.Trim();
    }
}