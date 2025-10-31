using System;
using Application.Module.Post.DTO;
using MediatR;

namespace Application.Module.Post.Commands;

public record UpdatePostCommand(int Id, UpdatePostRequest Request) : IRequest<UpdatePostResponse>;
