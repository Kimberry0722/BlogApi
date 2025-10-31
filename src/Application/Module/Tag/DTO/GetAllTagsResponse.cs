using System;

namespace Application.Module.Tag.DTO;

public record GetAllTagsResponse
{
    public List<TagDto> Tags { get; set; } = [];
}
