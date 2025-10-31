using System;
using Application.Module.Post.DTO;
using MediatR;

namespace Application.Module.Post.Commands;

public record CreatePostCommand(CreatePostRequest Request) : IRequest<CreatePostResponse>;