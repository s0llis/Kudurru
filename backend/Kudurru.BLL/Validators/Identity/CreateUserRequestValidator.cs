using FluentValidation;
using Kudurru.BLL.DTOs.Identity;

namespace Kudurru.BLL.Validators.Identity;

public class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserRequestValidator()
    {
        RuleFor(u => u.Username)
            .NotEmpty().WithMessage("Username cannot be empty.")
            .MaximumLength(150).WithMessage("Username length must not exceed 150 characters long.");
        
        RuleFor(u => u.Email)
            .NotEmpty().WithMessage("Email cannot be empty.")
            .EmailAddress().WithMessage("Invalid email.")
            .MaximumLength(250).WithMessage("Email length must not exceed 250 characters long.");

        RuleFor(u => u.Password)
            .NotEmpty().WithMessage("Password cannot be empty.");
    }
}