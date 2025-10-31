using System;
using Application.Module.Post.DTO;
using Application.Repositories;
using Domain.Entities;
using Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class PostRepository : IPostRepository
{
    private readonly ApplicationDbContext _dbcontext;

    public PostRepository(ApplicationDbContext dbcontext)
    {
        _dbcontext = dbcontext;
    }

    public Task<List<PostDto>> GetAllByUserIdAsync(Guid userId)
        => _dbcontext.Posts
        .Where(p => p.UserId == userId)
        .Select(p => new PostDto
        {
            Id = p.Id,
            Title = p.Title,
            Content = p.Content,
            Tags = p.Tags.Select(t => t.Name).ToList()
        })
        .ToListAsync();

    public Task<Post?> GetByIdAsync(int id)
        => _dbcontext.Posts
        .Include(p => p.Tags)
        .FirstOrDefaultAsync(p => p.Id == id);
        
    public async Task AddAsync(Post post)
    {
        await _dbcontext.Posts.AddAsync(post);
        await _dbcontext.SaveChangesAsync();
    }

    public async Task DeleteAsync(Post post)
    {
        _dbcontext.Posts.Remove(post);
        await _dbcontext.SaveChangesAsync();
    }

    public Task SaveAsync() 
        => _dbcontext.SaveChangesAsync();
}