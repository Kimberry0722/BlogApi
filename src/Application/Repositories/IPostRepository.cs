using System;
using Application.Module.Post.DTO;
using Domain.Entities;

namespace Application.Repositories;

public interface IPostRepository
{
    Task<List<PostDto>> GetAllByUserIdAsync(Guid userId); 
    Task<Post?> GetByIdAsync(int id);       
    Task AddAsync(Post post);     
    Task DeleteAsync(Post post);  
    Task SaveAsync();          
}
