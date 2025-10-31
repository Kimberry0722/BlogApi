using System;

namespace Domain.Entities;

public class User
{    
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Username { get; private set; } = default!;
    public string Email { get; private set; } = default!;
    public string PasswordHash { get; private set; } = default!;
    public DateTime? CreatedDate { get; private set; }

    // one-to-one
    public UserProfile Profile { get; private set; } = default!;
    // one-to-many
    public ICollection<Post> Posts { get; private set; } = new List<Post>();  

    private User() { }
        
    public static User Create(string username, string email, string passwordHash)
    {
        return new User
        {
            Username = username,
            Email = email,
            PasswordHash = passwordHash            
        };
    }
}
