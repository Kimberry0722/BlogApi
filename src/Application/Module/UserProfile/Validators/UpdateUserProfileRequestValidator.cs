using System;
using Application.Module.UserProfile.DTO;
using FluentValidation;

namespace Application.UserProfile.Validators;

internal sealed class UpdateUserProfileRequestValidator : AbstractValidator<UpdateUserProfileRequest>
{    
    public UpdateUserProfileRequestValidator()
    {        
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First Name is required.")
            .MaximumLength(100).WithMessage("First Name must not exceed 100 characters.");
     
        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last Name is required.")
            .MaximumLength(100).WithMessage("Last Name must not exceed 100 characters.");     
    }
}

