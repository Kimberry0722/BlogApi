using System;
using Application.Module.Tag.DTO;
using Application.Repositories;
using Domain.Entities;
using Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class TagRepository : ITagRepository
{
    private readonly ApplicationDbContext _dbcontext;

    public TagRepository(ApplicationDbContext dbcontext)
    {
        _dbcontext = dbcontext;
    }

    public Task<List<TagDto>> GetAllAsync()
        => _dbcontext.Tags
        .FromSqlRaw("SELECT DISTINCT ON (\"Name\") \"Id\", \"Name\" FROM \"Tags\" ORDER BY \"Name\", \"Id\"")
        .Select(t => new TagDto
        {
            Id = t.Id,
            Name = t.Name
        })
        .ToListAsync();

    public Task<List<Tag>> GetByNamesAsync(List<string> names)
        => _dbcontext.Tags.
        Where(t => names.Contains(t.Name))
        .ToListAsync();
            
    public async Task AddAsync(Tag tag)
    {
        await _dbcontext.Tags.AddAsync(tag);
        await _dbcontext.SaveChangesAsync();
    }
}