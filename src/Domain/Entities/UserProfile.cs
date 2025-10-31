using System;

namespace Domain.Entities;

public class UserProfile
{
    public int Id { get; private set; }
    public Guid UserId { get; private set; } 
    public string? FirstName { get; private set; } 
    public string? LastName { get; private set; }
    public string? Bio { get; private set; }
    public DateTime? CreatedDate { get; private set; } 
    public DateTime? UpdatedDate { get; private set; }

    // one-to-one    
    public User User { get; private set; } = default!;

    private UserProfile() { }

    public static UserProfile Create(Guid userId, string? firstName = null, string? lastName = null, string? bio = null)
    {
        return new UserProfile
        {
            UserId = userId,
            FirstName = firstName,
            LastName = lastName,
            Bio = bio
        };
    }

    public void Update(string? firstName = null, string? lastName = null, string? bio = null)
    {        
        FirstName = firstName;
        LastName = lastName;
        Bio = bio;
        UpdatedDate = DateTime.UtcNow;        
    }
}
