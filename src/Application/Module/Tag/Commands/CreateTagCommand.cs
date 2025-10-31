using System;
using Application.Module.Tag.DTO;
using MediatR;

namespace Application.Module.Tag.Commands;

public record CreateTagCommand(CreateTagRequest Request) : IRequest<CreateTagResponse>;
