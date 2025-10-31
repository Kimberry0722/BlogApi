using System;
using Application.Common.Interfaces;
using Application.Module.Post.DTO;
using Application.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Module.Post.Commands;

public class CreatePostCommandHandler : IRequestHandler<CreatePostCommand, CreatePostResponse>
{
    private readonly IPostRepository _postRepository;  
    private readonly ITagRepository _tagRepository;
    private readonly IHttpUserContext _httpUserContext;
    private readonly ILogger<CreatePostCommandHandler> _logger;  
    private readonly ICacheService _cache;
    private const string CacheKey = "tags:all";       
    

    public CreatePostCommandHandler(IPostRepository postRepository, ITagRepository tagRepository,
    IHttpUserContext httpUserContext, ILogger<CreatePostCommandHandler> logger,
    ICacheService cache)
    {
        _postRepository = postRepository;  
        _tagRepository = tagRepository;
        _httpUserContext = httpUserContext;
        _logger = logger;
        _cache = cache;
    }

    public async Task<CreatePostResponse> Handle(CreatePostCommand command, CancellationToken cancellationToken)
    {        
        var request = command.Request;

        var existingTags = await _tagRepository.GetByNamesAsync(request.Tags);

        var tags = new List<Domain.Entities.Tag>();
        var isNewTagCreated = false;
    
        foreach (var tagName in request.Tags)
        {
            var existingTag = existingTags.FirstOrDefault(t => t.Name == tagName);

            if (existingTag is not null)
            {
                tags.Add(existingTag);               
            }
            else
            {
                _logger.LogInformation("Creating new tag: {TagName}", tagName);
                tags.Add(Domain.Entities.Tag.Create(tagName));
                isNewTagCreated = true;
            }
        }

        var userId = _httpUserContext.UserId;        
        var post = Domain.Entities.Post.Create(request.Title, request.Content, userId, tags);
        await _postRepository.AddAsync(post);
    
        if (isNewTagCreated)
        {
            await _cache.RemoveAsync(CacheKey); // invalidate cache
        }

        return new CreatePostResponse()
        {
            Id = post.Id,
            Title = post.Title,
            Content = post.Content,
            Tags = post.Tags.Select(t => t.Name).ToList()
        };        
    }
}