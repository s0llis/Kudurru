using Kudurru.DAL.Enums;

namespace Kudurru.DAL.Entities.Identity;

public class User : BaseEntity<Guid>
{
    public string Username { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public string PasswordHash { get; private set; } = null!;
    public UserRoles Role { get; private set; } = UserRoles.User;
    
    protected User() {}

    public User(string username, string email, string passwordHash, UserRoles role = UserRoles.User)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(username);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);

        username = username.Trim();
        email = email.Trim();
        
        if(username.Length > 150) 
            throw new ArgumentException("Username should not exceed 150 character long.", nameof(username));
        
        if(email.Length > 250) 
            throw new ArgumentException("Email should not exceed 250 character long.", nameof(email));

        Id = Guid.NewGuid();
        Username = username;
        Email = email;
        PasswordHash = passwordHash;
        Role = role;
    }
}
