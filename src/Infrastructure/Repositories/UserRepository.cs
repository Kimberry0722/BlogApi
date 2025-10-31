using System;
using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _dbcontext;

    public UserRepository(ApplicationDbContext dbcontext)
    {
        _dbcontext = dbcontext;
    }

    public Task<User?> GetByEmailAsync(string email)
        => _dbcontext.Users.FirstOrDefaultAsync(u => u.Email == email);

    public Task<bool> EmailExistsAsync(string email)
        => _dbcontext.Users.AnyAsync(u => u.Email == email);

    public Task<bool> UsernameExistsAsync(string username)
        => _dbcontext.Users.AnyAsync(u => u.Username == username);

    public async Task AddAsync(User user)
    {
        await _dbcontext.Users.AddAsync(user);
        await _dbcontext.SaveChangesAsync();
    }        
}

