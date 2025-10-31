using System;
using Domain.Entities;

namespace Domain.Repositories;

public interface IUserProfileRepository
{
    Task<UserProfile?> GetByUserIdAsync(Guid userId);    
    Task AddAsync(UserProfile userProfile);     
    Task SaveAsync();   
}