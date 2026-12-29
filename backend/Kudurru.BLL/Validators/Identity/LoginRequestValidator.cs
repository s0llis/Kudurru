using FluentValidation;
using Kudurru.BLL.DTOs.Identity;

namespace Kudurru.BLL.Validators.Identity;

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(l => l.Email)
            .NotEmpty().WithMessage("Email cannot be empty.")
            .EmailAddress().WithMessage("Invalid email.")
            .MaximumLength(150).WithMessage("Email length must not exceed 250 characters long.")
            .When(l => l.Email != null);
        
        RuleFor(u => u.Username)
            .NotEmpty().WithMessage("Username cannot be empty.")
            .MaximumLength(250).WithMessage("Username length must not exceed 150 characters long.")
            .When(l => l.Username != null);

        RuleFor(u => u.Password)
            .NotEmpty().WithMessage("Password cannot be empty.");
    }
}