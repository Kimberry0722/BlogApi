using System;

namespace Application.Common.Interfaces;

public interface IHttpUserContext
{
    Guid UserId { get; }
    string Username { get; }
}

