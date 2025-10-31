using Application.Module.Tag.Commands;
using Application.Module.Tag.DTO;
using Application.Module.Tag.Queries;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using SharedKernel;

namespace Api.Controllers
{    
    [Route("api/[controller]")]
    [ApiController]
    public class TagController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<TagController> _logger;    
        private readonly IValidator<CreateTagRequest> _createTagRequestValidator;

        public TagController(IMediator mediator, ILogger<TagController> logger, IValidator<CreateTagRequest> createTagRequestValidator)
        {
            _mediator = mediator;
            _logger = logger;      
            _createTagRequestValidator = createTagRequestValidator;
        }

        [HttpPost]
        public async Task<IActionResult> CreateTag([FromBody] CreateTagRequest request)
        {
            var validationResult = await _createTagRequestValidator.ValidateAsync(request);

            if (!validationResult.IsValid)
                throw new ValidationException(validationResult.Errors);

            var command = new CreateTagCommand(request);
            var result = await _mediator.Send(command);

            return Ok(ApiResponse.Success(result, 200, "Create tag successfully."));
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTags()
        {            
            var query = new GetAllTagsQuery();
            var result = await _mediator.Send(query);

            return Ok(ApiResponse.Success(result, 200, "Get all tags successfully."));
        }
    }
}
