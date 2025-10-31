using System;

namespace Application.Module.Post.DTO;

public record UpdatePostResponse
{
    public int Id { get; init; }
    public string Title { get; init; } = default!;
    public string Content { get; init; } = default!;
    public List<string> Tags { get; init; } = [];
}
