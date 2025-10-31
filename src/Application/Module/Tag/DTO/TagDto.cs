using System;

namespace Application.Module.Tag.DTO;

public record TagDto
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
}
