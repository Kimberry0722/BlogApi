using System;

namespace Application.Module.Authentication.DTO.Register;

public record RegisterResponse
{    
    public string Username { get; init; } = String.Empty;
    public string Email { get; init; } = String.Empty;
}
