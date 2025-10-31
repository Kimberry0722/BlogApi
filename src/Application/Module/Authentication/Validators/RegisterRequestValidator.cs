using System;
using Application.Module.Authentication.DTO.Register;
using Domain.Repositories;
using FluentValidation;

namespace Application.Module.Authentication.Validators;

internal sealed class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    private readonly IUserRepository _userRepository;

    public RegisterRequestValidator(IUserRepository userRepository)
    {
        _userRepository = userRepository;

        // Email validation
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .Matches(@"^[^@\s]+@[^@\s]+\.[^@\s]+$").WithMessage("A valid email address is required.")
            // .EmailAddress().WithMessage("A valid email address is required.")
            .MustAsync(async (email, ct) =>
             {
                return !await _userRepository.EmailExistsAsync(email);
             }).WithMessage("Email is already taken.");

        // Username validation
        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("Username is required.")
            .MinimumLength(3).WithMessage("Username must be at least 3 characters long.")
            .MaximumLength(100).WithMessage("Username must not exceed 100 characters.")
            .MustAsync(async (username, ct) =>
             {
                return !await _userRepository.UsernameExistsAsync(username);
             }).WithMessage("Username is already taken.");

        // Password validation
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters.")            
            .Matches(@"[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
            .Matches(@"[a-z]").WithMessage("Password must contain at least one lowercase letter.")
            .Matches(@"\d").WithMessage("Password must contain at least one number.")
            .Matches(@"[!@#$%^&*(),.?""':{}|<>]").WithMessage("Password must contain at least one special character.")
            .Matches(@"^\S+$").WithMessage("Password cannot contain whitespace.");        

        RuleFor(x => x.ConfirmPassword)
            .NotEmpty().WithMessage("Confirm password is required.")
            .Equal(x => x.Password).WithMessage("Passwords do not match.");
    }
}
