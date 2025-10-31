using System;
using Application.Module.Authentication.DTO.Login;
using MediatR;

namespace Application.Module.Authentication.Commands;

public record LoginCommand(LoginRequest Request) : IRequest<LoginResponse>;