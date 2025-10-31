using System;

namespace Domain.Entities;

public class Tag
{
    public int Id { get; private set; }
    public string Name { get; private set; } = default!;    
    
    // Many-to-many
    public ICollection<Post> Posts { get; private set; } = new List<Post>();

    private Tag() { }

    public static Tag Create(string name)
    {
        return new Tag
        {
            Name = name
        };
    }
}
