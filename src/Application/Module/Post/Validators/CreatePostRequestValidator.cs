using System;
using Application.Module.Post.DTO;
using FluentValidation;

namespace Application.Module.Tag.Validators;

internal sealed class CreatePostRequestValidator : AbstractValidator<CreatePostRequest>
{    
    public CreatePostRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MinimumLength(5).WithMessage("Title must be at least 5 characters long.")
            .MaximumLength(100).WithMessage("Title must not exceed 100 characters.");

        RuleFor(x => x.Content)
            .NotEmpty().WithMessage("Content is required.");    

        RuleForEach(x => x.Tags)
            .NotNull()            
            .Must(tags => tags.Length != 0).WithMessage("At least one tag is required.");
    }
}
