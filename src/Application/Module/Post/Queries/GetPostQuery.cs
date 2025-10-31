using System;
using Application.Module.Post.DTO;
using MediatR;

namespace Application.Module.Post.Queries;

public record GetPostQuery() : IRequest<GetPostResponse>;