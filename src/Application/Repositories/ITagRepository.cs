using System;
using Application.Module.Tag.DTO;

namespace Application.Repositories;

public interface ITagRepository
{
    Task<List<TagDto>> GetAllAsync(); 
    Task<List<Domain.Entities.Tag>> GetByNamesAsync(List<string> name);         
    Task AddAsync(Domain.Entities.Tag tag);        
}