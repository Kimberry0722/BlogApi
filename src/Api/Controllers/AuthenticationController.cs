using Application.Module.Authentication.Commands;
using Application.Module.Authentication.DTO.Login;
using Application.Module.Authentication.DTO.Register;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using SharedKernel;

namespace Api.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<AuthenticationController> _logger;
        private readonly IValidator<RegisterRequest> _registerRequestValidator;
        private readonly IValidator<LoginRequest> _loginRequestValidator;
        
        public AuthenticationController(IMediator mediator, ILogger<AuthenticationController> logger, IValidator<RegisterRequest> registerRequestValidator
        , IValidator<LoginRequest> loginRequestValidator
        )
        {
            _mediator = mediator;
            _logger = logger;
            _registerRequestValidator = registerRequestValidator;
            _loginRequestValidator = loginRequestValidator;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var validationResult = await _registerRequestValidator.ValidateAsync(request);

            if (!validationResult.IsValid)
                throw new ValidationException(validationResult.Errors);
            
            var command = new RegisterCommand(request);
            var result = await _mediator.Send(command);            
            
            return Ok(ApiResponse.Success(result, 200, "User registered successfully."));
        }
            
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var validationResult = await _loginRequestValidator.ValidateAsync(request);

            if (!validationResult.IsValid)
                throw new ValidationException(validationResult.Errors);
            
            var command = new LoginCommand(request);
            var result = await _mediator.Send(command);            
            
            return Ok(ApiResponse.Success(result, 200, "User login successfully."));
        }    
    }
}
