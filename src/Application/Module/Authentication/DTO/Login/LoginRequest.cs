using System;

namespace Application.Module.Authentication.DTO.Login;

public record LoginRequest
{
    public string Email { get; init; } = String.Empty;
    public string Password { get; init; } = String.Empty;
}
