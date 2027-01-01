namespace Kudurru.DAL.Entities.Sites;

public class SiteOffer
{
    public int Id { get; private set; }
    public int SiteId { get; private set; }
    public Site Site { get; private set; } = null!;
    public int Price { get; private set; }
    public string Currency { get; private set; } = null!;
    public string Source { get; private set; } = null!;
    
    internal SiteOffer() {}

    internal SiteOffer(int siteId, int price, string currency, string source)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(price);
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);
        ArgumentException.ThrowIfNullOrWhiteSpace(source);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(siteId);

        currency = currency.Trim().ToUpperInvariant();
        source = source.Trim();
        
        if(currency.Length != 3)
            throw new ArgumentException("Currency must be a 3-letter code.", nameof(currency));
    
        if(source.Length > 500)
            throw new ArgumentException("Source should not exceed 500 character long.", nameof(source));
        
        Price = price;
        Currency = currency;
        Source = source;
        SiteId = siteId;
    }
}