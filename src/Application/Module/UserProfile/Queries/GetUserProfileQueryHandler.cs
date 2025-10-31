using System;
using Application.Common.Interfaces;
using Application.Module.UserProfile.DTO;
using Application.Module.UserProfile.Queries;
using Domain.Repositories;
using MediatR;

namespace Application.UserProfile.Queries;

public class GetUserProfileQueryHandler : IRequestHandler<GetUserProfileQuery, GetUserProfileResponse>
{    
    private readonly IUserProfileRepository _userProfileRepository;    
    private readonly IHttpUserContext _httpUserContext; 

    public GetUserProfileQueryHandler(     
        IUserProfileRepository userProfileRepository,
        IHttpUserContext httpUserContext)
    {        
        _userProfileRepository = userProfileRepository;     
        _httpUserContext = httpUserContext;
    }

    public async Task<GetUserProfileResponse> Handle(GetUserProfileQuery query, CancellationToken cancellationToken)
    {        
        var userId = _httpUserContext.UserId; 

        var profile = await _userProfileRepository.GetByUserIdAsync(userId);

        if (profile is null) 
            throw new KeyNotFoundException("User profile not found");

        return new GetUserProfileResponse()
        {
            FirstName = profile.FirstName,
            LastName = profile.LastName,
            Bio = profile.Bio,
        };
    }
}
