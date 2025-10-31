using System;
using Application.Common.Interfaces;
using Application.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Module.Post.Commands;

public class DeletePostCommandHandler : IRequestHandler<DeletePostCommand, int>
{
    private readonly IPostRepository _postRepository;  
    private readonly IHttpUserContext _httpUserContext;
    private readonly ILogger<DeletePostCommandHandler> _logger;      

    public DeletePostCommandHandler(IPostRepository postRepository,
    IHttpUserContext httpUserContext, ILogger<DeletePostCommandHandler> logger)
    {
        _postRepository = postRepository;          
        _httpUserContext = httpUserContext;
        _logger = logger;
    }

    public async Task<int> Handle(DeletePostCommand command, CancellationToken cancellationToken)
    {
        var id = command.Id;
        
        var post = await _postRepository.GetByIdAsync(id);

        if (post is null)
            throw new KeyNotFoundException($"Post {id} not found");

        if (post.UserId != _httpUserContext.UserId)
            throw new UnauthorizedAccessException("You are not authorized to delete this post.");

        await _postRepository.DeleteAsync(post);

        return post.Id;
    }
}
