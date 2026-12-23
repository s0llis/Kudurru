namespace Kudurru.DAL.Entities.Sites;

public class Site
{
    public int Id { get; private set; }
    public string Url { get; private set; } = null!;
    public string? Niche { get; private set; }
    public string? Country { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;
    public SiteHealth SiteHealth { get; private set; } = null!;
    public ICollection<SiteOffer>? SiteOffers { get; private set; }
    
    protected Site() {}

    public Site(string url, string? niche = null, string? country = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(url);
        
        url = url.Trim();
        niche = string.IsNullOrWhiteSpace(niche) ? null : niche.Trim();
        country = string.IsNullOrWhiteSpace(country) ? null : country.Trim();
        
        if(url.Length > 500)
            throw new ArgumentException("URL should not exceed 500 character long.", nameof(url));
        
        if(niche?.Length > 100)
            throw new ArgumentException("Niche should not exceed 100 character long.", nameof(url));
        
        if(country?.Length > 100)
            throw new ArgumentException("Country should not exceed 100 character long.", nameof(url));

        Url = url;
        Niche = niche;
        Country = country;
        SiteHealth = new SiteHealth();
    }
}