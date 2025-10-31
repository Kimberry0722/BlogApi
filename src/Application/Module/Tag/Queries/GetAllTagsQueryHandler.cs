using System;
using Application.Common.Interfaces;
using Application.Module.Tag.DTO;
using Application.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Module.Tag.Queries;

public class GetAllTagsQueryHandler : IRequestHandler<GetAllTagsQuery, GetAllTagsResponse>
{
    private readonly ITagRepository _tagRepository; 
    private readonly ILogger<GetAllTagsQueryHandler> _logger;
    private readonly ICacheService _cache;
    private const string CacheKey = "tags:all";       

    public GetAllTagsQueryHandler(ITagRepository tagRepository, ILogger<GetAllTagsQueryHandler> logger, ICacheService cache)
    {
        _tagRepository = tagRepository;     
        _logger = logger;
        _cache = cache;
    }

    public async Task<GetAllTagsResponse> Handle(GetAllTagsQuery query, CancellationToken cancellationToken)
    {
        var cached = await _cache.GetAsync<List<TagDto>>(CacheKey);
        if (cached is not null)
        {
            _logger.LogInformation("Retrieved tags from cache.");
            return new GetAllTagsResponse()
            {
                Tags = cached
            };
        }

        var tags = await _tagRepository.GetAllAsync();

        await _cache.SetAsync(CacheKey, tags, TimeSpan.FromMinutes(30));
         
         _logger.LogInformation("Retrieved tags from db.");
        return new GetAllTagsResponse()
        {
            Tags = tags
        };
    }
}
