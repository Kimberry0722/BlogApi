using System;
using Application.Common.Interfaces;
using Application.Module.Tag.DTO;
using Application.Repositories;
using MediatR;

namespace Application.Module.Tag.Commands;

public class CreateTagCommandHandler : IRequestHandler<CreateTagCommand, CreateTagResponse>
{
    private readonly ITagRepository _tagRepository;   
    private readonly ICacheService _cache;
    private const string CacheKey = "tags:all";      

    public CreateTagCommandHandler(     
        ITagRepository tagRepository, ICacheService cache)
    {
        _tagRepository = tagRepository;    
        _cache = cache;         
    }

    public async Task<CreateTagResponse> Handle(CreateTagCommand command, CancellationToken cancellationToken)
    {                
        var request = command.Request;        
        var tag = Domain.Entities.Tag.Create(request.Name);

        await _tagRepository.AddAsync(tag);

        await _cache.RemoveAsync(CacheKey); // invalidate cache

        return new CreateTagResponse()
        {            
            Name = tag.Name
        };        
    }
}
