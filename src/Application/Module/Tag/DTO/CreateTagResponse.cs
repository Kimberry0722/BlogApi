using System;

namespace Application.Module.Tag.DTO;

public record CreateTagResponse
{    
    public string Name { get; init; } = String.Empty;
}

