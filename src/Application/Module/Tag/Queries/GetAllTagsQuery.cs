using System;
using Application.Module.Tag.DTO;
using MediatR;

namespace Application.Module.Tag.Queries;

public record GetAllTagsQuery() : IRequest<GetAllTagsResponse>;
