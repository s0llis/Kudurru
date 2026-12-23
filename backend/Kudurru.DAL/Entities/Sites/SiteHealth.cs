using Kudurru.DAL.Enums;

namespace Kudurru.DAL.Entities.Sites;

public class SiteHealth
{
    public int SiteId { get; private set; }
    public Site Site { get; private set; } = null!;
    public SiteStatuses Status { get; private set; } = SiteStatuses.Pending;
    public SiteStatuses? PreviousStatus { get; private set; }
    public int? ErrorCount { get; private set; }
    public DateTimeOffset? NextCheckAt { get; private set; } = DateTimeOffset.UtcNow;
    
    internal SiteHealth() {}
}