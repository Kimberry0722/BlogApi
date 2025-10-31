using System;
using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class UserProfileRepository : IUserProfileRepository
{
    private readonly ApplicationDbContext _dbcontext;

    public UserProfileRepository(ApplicationDbContext dbcontext)
    {
        _dbcontext = dbcontext;
    }

    public Task<UserProfile?> GetByUserIdAsync(Guid userId)
        => _dbcontext.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);

    public async Task AddAsync(UserProfile userProfile)
    {
        await _dbcontext.UserProfiles.AddAsync(userProfile);
        await _dbcontext.SaveChangesAsync();
    }

    public Task SaveAsync() 
        => _dbcontext.SaveChangesAsync();
}
