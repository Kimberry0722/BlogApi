using System;
using Application.Module.Authentication.DTO.Register;
using MediatR;

namespace Application.Module.Authentication.Commands;

public record RegisterCommand(RegisterRequest Request) : IRequest<RegisterResponse>;