using System;
using System.Security.Claims;
using Application.Common.Interfaces;

namespace Api.Services;

public class HttpUserContext : IHttpUserContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HttpUserContext(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid UserId => Guid.Parse(_httpContextAccessor.HttpContext!.User
        .FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException());

    public string Username => _httpContextAccessor.HttpContext!.User
        .FindFirstValue(ClaimTypes.Name) ?? string.Empty;
}
