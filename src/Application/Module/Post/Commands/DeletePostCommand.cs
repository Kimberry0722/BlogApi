using System;
using MediatR;

namespace Application.Module.Post.Commands;

public record DeletePostCommand(int Id) : IRequest<int>;
