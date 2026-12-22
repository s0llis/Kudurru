namespace Kudurru.DAL.Entities;

public class SiteOffer
{
    public int SiteId { get; private set; }
    public Site Site { get; private set; } = null!;
    public int Price { get; private set; }
    public string Currency { get; private set; } = null!;
    public string Source { get; private set; } = null!;
    
    protected SiteOffer() {}

    public SiteOffer(int price, string currency, string source)
    {
        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("URL is required.", nameof(currency));
        
        if (string.IsNullOrWhiteSpace(source))
            throw new ArgumentException("URL is required.", nameof(source));

        Price = price;
        Currency = currency;
        Source = source;
    }
}