using Kudurru.DAL.Entities.Tables;

namespace Kudurru.DAL.Entities.Sites;

public class Site : BaseEntity<int>
{
    public string Host { get; private set; } = null!;
    public string? Niche { get; private set; }
    public string? Country { get; private set; }
    public SiteHealth SiteHealth { get; private set; } = null!;
    public ICollection<SiteOffer>? SiteOffers { get; private set; }
    public int SheetId { get; private set; }
    public Sheet Sheet { get; private set; } = null!;
    
    internal Site() {}

    public Site(string host, int sheetId, string? niche = null, string? country = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(host);
        
        host = host.Trim();
        niche = string.IsNullOrWhiteSpace(niche) ? null : niche.Trim();
        country = string.IsNullOrWhiteSpace(country) ? null : country.Trim();
        
        if(host.Length > 500)
            throw new ArgumentException("URL should not exceed 500 character long.", nameof(host));
        
        if(niche?.Length > 100)
            throw new ArgumentException("Niche should not exceed 100 character long.", nameof(niche));
        
        if(country?.Length > 100)
            throw new ArgumentException("Country should not exceed 100 character long.", nameof(country));

        Host = host;
        Niche = niche;
        Country = country;
        SiteHealth = new SiteHealth();
    }

    public void UpdateHost(string host) => Host = host.Trim();
    public void UpdateNiche(string niche) => Niche = string.IsNullOrWhiteSpace(niche) ? null : niche.Trim();
    public void UpdateCountry(string country) => Country = string.IsNullOrWhiteSpace(country) ? null : country.Trim();
}