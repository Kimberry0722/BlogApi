using Application.Module.Post.Commands;
using Application.Module.Post.DTO;
using Application.Module.Post.Queries;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SharedKernel;

namespace Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PostController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<PostController> _logger;
        private readonly IValidator<CreatePostRequest> _createPostRequestValidator;
        private readonly IValidator<UpdatePostRequest> _updatePostRequestValidator;

        public PostController(IMediator mediator, ILogger<PostController> logger,
        IValidator<CreatePostRequest> createPostRequestValidator,
        IValidator<UpdatePostRequest> updatePostRequestValidator)  
        {
            _mediator = mediator;
            _logger = logger;
            _createPostRequestValidator = createPostRequestValidator;
            _updatePostRequestValidator = updatePostRequestValidator;
        }

        [HttpGet]
        public async Task<IActionResult> GetPost()
        {
            var query = new GetPostQuery();
            var result = await _mediator.Send(query);

            return Ok(ApiResponse.Success(result, 200, "Get post successfully."));
        }

        [HttpPost]
        public async Task<IActionResult> CreatePost([FromBody] CreatePostRequest request)
        {
            var validationResult = await _createPostRequestValidator.ValidateAsync(request);

            if (!validationResult.IsValid)
                throw new ValidationException(validationResult.Errors);

            var command = new CreatePostCommand(request);
            var result = await _mediator.Send(command);

            return Ok(ApiResponse.Success(result, 200, "Create post successfully."));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdatePost([FromRoute] int id, [FromBody] UpdatePostRequest request)
        {
            request.Id = id;
            var validationResult = await _updatePostRequestValidator.ValidateAsync(request);

            if (!validationResult.IsValid)
                throw new ValidationException(validationResult.Errors);

            var command = new UpdatePostCommand(id, request);
            var result = await _mediator.Send(command);

            return Ok(ApiResponse.Success(result, 200, "Update post successfully."));
        }
        
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeletePost([FromRoute] int id)
        {        
            var command = new DeletePostCommand(id);            
            var result = await _mediator.Send(command);

            return Ok(ApiResponse.Success(result, 200, "Delete post successfully."));
        }
    }
}
