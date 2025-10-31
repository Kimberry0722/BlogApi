using Application.Module.UserProfile.Commands;
using Application.Module.UserProfile.DTO;
using Application.Module.UserProfile.Queries;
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
    public class UserProfileController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<UserProfileController> _logger;    
        private readonly IValidator<UpdateUserProfileRequest> _updateUserProfileRequestValidator;

        public UserProfileController(IMediator mediator, ILogger<UserProfileController> logger, IValidator<UpdateUserProfileRequest> updateUserProfileRequestValidator)
        {
            _mediator = mediator;
            _logger = logger;      
            _updateUserProfileRequestValidator = updateUserProfileRequestValidator;
        }

        [HttpGet("view")]
        public async Task<IActionResult> GetProfile()
        {
            var query = new GetUserProfileQuery();
            var result = await _mediator.Send(query);

            return Ok(ApiResponse.Success(result, 200, "Get profile successfully."));
        }
        
        [HttpPut("update")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateUserProfileRequest request)
        {        
            var validationResult = await _updateUserProfileRequestValidator.ValidateAsync(request);

            if (!validationResult.IsValid)
                throw new ValidationException(validationResult.Errors);

            var command = new UpdateUserProfileCommand(request);            
            var result = await _mediator.Send(command);

            return Ok(ApiResponse.Success(result, 200, "Update profile successfully."));
        }
    }
}
