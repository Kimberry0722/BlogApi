using System;

namespace Application.Module.Post.DTO;

public record CreatePostRequest
{
    public string Title { get; init; } = String.Empty;
    public string Content { get; init; } = String.Empty;
    public List<string> Tags { get; init; } = [];
}


