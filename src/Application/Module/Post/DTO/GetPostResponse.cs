using System;

namespace Application.Module.Post.DTO;

public class GetPostResponse
{
    public List<PostDto> Posts { get; set; } = [];
}
