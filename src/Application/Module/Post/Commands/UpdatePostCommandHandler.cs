using System;
using Application.Common.Interfaces;
using Application.Module.Post.DTO;
using Application.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Module.Post.Commands;

public class UpdatePostCommandHandler : IRequestHandler<UpdatePostCommand, UpdatePostResponse>
{
    private readonly IPostRepository _postRepository;  
    private readonly ITagRepository _tagRepository;
    private readonly IHttpUserContext _httpUserContext;
    private readonly ILogger<UpdatePostCommandHandler> _logger;
    private readonly ICacheService _cache;
    private const string CacheKey = "tags:all";         

    public UpdatePostCommandHandler(IPostRepository postRepository, ITagRepository tagRepository,
    IHttpUserContext httpUserContext, ILogger<UpdatePostCommandHandler> logger, ICacheService cache)
    {
        _postRepository = postRepository;  
        _tagRepository = tagRepository;
        _httpUserContext = httpUserContext;
        _logger = logger;
        _cache = cache;
    }

    public async Task<UpdatePostResponse> Handle(UpdatePostCommand command, CancellationToken cancellationToken)
    {
        var id = command.Id;
        var request = command.Request;        
        
        var post = await _postRepository.GetByIdAsync(id);

        if (post is null)
            throw new KeyNotFoundException($"Post {id} not found");

        if (post.UserId != _httpUserContext.UserId)
            throw new UnauthorizedAccessException("You are not authorized to update this post.");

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

        post.Update(
            request.Title,
            request.Content,
            tags);                
        await _postRepository.SaveAsync();

        if (isNewTagCreated)
        {
            await _cache.RemoveAsync(CacheKey); // invalidate cache
        }
        
        return new UpdatePostResponse()
        {
            Id = post.Id,
            Title = post.Title,
            Content = post.Content,
            Tags = post.Tags.Select(t => t.Name).ToList()
        };
    }
}
