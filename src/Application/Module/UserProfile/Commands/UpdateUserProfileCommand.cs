using System;
using Application.Module.UserProfile.DTO;
using MediatR;

namespace Application.Module.UserProfile.Commands;

public record UpdateUserProfileCommand(UpdateUserProfileRequest Request) : IRequest<UpdateUserProfileResponse>;
