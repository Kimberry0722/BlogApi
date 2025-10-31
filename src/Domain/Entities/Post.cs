using System;

namespace Domain.Entities;

public class Post
{
    public int Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Title { get; private set; } = default!;
    public string Content { get; private set; } = default!;
    public DateTime? CreatedDate { get; private set; } 
    public DateTime? UpdatedDate { get; private set; }

    // Many-to-one
    public User Author { get; private set; } = default!;   

    // Many-to-many
    public ICollection<Tag> Tags { get; private set; } = new List<Tag>();

    private Post() { }

    public static Post Create(string title, string content, Guid userId, List<Tag> tags)
    {
        return new Post
        {
            Title = title,
            Content = content,
            UserId = userId,
            Tags = tags
        };
    }

    public void Update(string title, string content, List<Tag> tags)
    {
        Title = title;
        Content = content;

        Tags.Clear();
        foreach (var tag in tags)
        {
            Tags.Add(tag);
        }        
        UpdatedDate = DateTime.UtcNow;        
    }
}
