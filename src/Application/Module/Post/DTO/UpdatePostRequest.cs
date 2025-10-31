using System;

namespace Application.Module.Post.DTO;

public record UpdatePostRequest
{    
    public int Id { get; set; }
    public string Title { get; init; } = String.Empty;
    public string Content { get; init; } = String.Empty;
    public List<string> Tags { get; init; } = [];
}
