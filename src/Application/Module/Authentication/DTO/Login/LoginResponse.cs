using System;

namespace Application.Module.Authentication.DTO.Login;

public record LoginResponse
{
    public string Token { get; init; } = String.Empty;
}
