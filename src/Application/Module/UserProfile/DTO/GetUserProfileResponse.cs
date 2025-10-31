using System;

namespace Application.Module.UserProfile.DTO;

public record GetUserProfileResponse
{
    public string? FirstName { get; init; } 
    public string? LastName { get; init; } 
    public string? Bio { get; init; } 
}
