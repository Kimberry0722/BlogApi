using System;
using Application.Module.Tag.DTO;
using FluentValidation;

namespace Application.Module.Tag.Validators;

internal sealed class CreateTagRequestValidator : AbstractValidator<CreateTagRequest>
{    
    public CreateTagRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Tag cannot be empty.");            
    }
}
