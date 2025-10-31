using System;
using Application.Common.Interfaces;
using Application.Module.Post.DTO;
using Application.Repositories;
using MediatR;

namespace Application.Module.Post.Queries;

public class GetPostQueryHandler : IRequestHandler<GetPostQuery, GetPostResponse>
{    
    private readonly IPostRepository _postRepository;    
    private readonly IHttpUserContext _httpUserContext; 

    public GetPostQueryHandler(     
        IPostRepository postRepository,
        IHttpUserContext httpUserContext)
    {        
        _postRepository = postRepository;     
        _httpUserContext = httpUserContext;
    }

    public async Task<GetPostResponse> Handle(GetPostQuery query, CancellationToken cancellationToken)
    {        
        var userId = _httpUserContext.UserId; 

        var posts = await _postRepository.GetAllByUserIdAsync(userId);

        return new GetPostResponse()
        {
            Posts = posts
        };
    }
}