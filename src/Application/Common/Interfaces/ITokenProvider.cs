using System;
using Domain.Entities;

namespace Application.Common.Interfaces;

public interface ITokenProvider
{
    string GenerateToken(User user);
}
