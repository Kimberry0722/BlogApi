using System;

namespace Application.Module.Tag.DTO;

public record CreateTagRequest
{
    public string Name { get; init; } = String.Empty;
}
