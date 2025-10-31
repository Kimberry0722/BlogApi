using System;
using Application.Module.Authentication.DTO.Login;
using FluentValidation;

namespace Application.Module.Authentication.Validators;

internal sealed class LoginRequestValidator : AbstractValidator<LoginRequest>
{    
    public LoginRequestValidator()
    {
        // Email validation
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.");

        // Password validation
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.");
    }
}
