using System;
using Application.Common.Interfaces;
using Application.Module.Authentication.DTO.Register;
using Domain.Entities;
using Domain.Repositories;
using MediatR;

namespace Application.Module.Authentication.Commands;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, RegisterResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IUserProfileRepository _userProfileRepository;
    private readonly IPasswordHasher _passwordHasher;

    public RegisterCommandHandler(
        IUserRepository userRepository,
        IUserProfileRepository userProfileRepository,
        IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _userProfileRepository = userProfileRepository;
        _passwordHasher = passwordHasher;        
    }

    public async Task<RegisterResponse> Handle(RegisterCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;

        var passwordHash = _passwordHasher.Hash(request.Password);
        
        var user = User.Create(request.Username, request.Email, passwordHash);

        await _userRepository.AddAsync(user);

        // Create associated user profile
        var profile = Domain.Entities.UserProfile.Create(user.Id);

        await _userProfileRepository.AddAsync(profile);
    
        return new RegisterResponse()
        {            
            Username = user.Username,
            Email = user.Email
        };        
    }
}
