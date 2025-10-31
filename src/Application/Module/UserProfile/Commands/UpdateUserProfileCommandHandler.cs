using System;
using Application.Common.Interfaces;
using Application.Module.UserProfile.Commands;
using Application.Module.UserProfile.DTO;
using Domain.Repositories;
using MediatR;

namespace Application.UserProfile.Commands;

public class UpdateUserProfileCommandHandler : IRequestHandler<UpdateUserProfileCommand, UpdateUserProfileResponse>
{    
    private readonly IUserProfileRepository _userProfileRepository;    
    private readonly IHttpUserContext _httpUserContext; 

    public UpdateUserProfileCommandHandler(     
        IUserProfileRepository userProfileRepository,
        IHttpUserContext httpUserContext)
    {        
        _userProfileRepository = userProfileRepository;     
        _httpUserContext = httpUserContext;
    }

    public async Task<UpdateUserProfileResponse> Handle(UpdateUserProfileCommand command, CancellationToken cancellationToken)
    {        
        var userId = _httpUserContext.UserId; 

        var profile = await _userProfileRepository.GetByUserIdAsync(userId);

        if (profile is null)
            throw new KeyNotFoundException("User profile not found");

        var request = command.Request;

        profile.Update(
            request.FirstName,
            request.LastName,
            request.Bio);
        
        await _userProfileRepository.SaveAsync();

        return new UpdateUserProfileResponse()
        {
            FirstName = profile.FirstName,
            LastName = profile.LastName,
            Bio = profile.Bio,
        };
    }
}