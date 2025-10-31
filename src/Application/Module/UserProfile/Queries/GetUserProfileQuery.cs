using System;
using Application.Module.UserProfile.DTO;
using MediatR;

namespace Application.Module.UserProfile.Queries;

public record GetUserProfileQuery() : IRequest<GetUserProfileResponse>;
