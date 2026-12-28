namespace Kudurru.DAL.Entities.Identity;

public class RefreshToken : BaseEntity<int>
{
    public string TokenHash { get; private set; } = null!;
    public DateTimeOffset ExpiresAt { get; private set; }
    public DateTimeOffset? RevokedAt { get; private set; }
    public Guid UserId { get; private set; }
    public User User { get; private set; } = null!;
    
    internal RefreshToken() {}

    public RefreshToken(string tokenHash, DateTimeOffset expiresAt, Guid userId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tokenHash);

        TokenHash = tokenHash.Trim();
        ExpiresAt = expiresAt;
        UserId = userId;
    }

    public void RevokeToken(DateTimeOffset now) => RevokedAt ??= now;
}