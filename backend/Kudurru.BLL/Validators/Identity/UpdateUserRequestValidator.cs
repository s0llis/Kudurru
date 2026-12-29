using FluentValidation;
using Kudurru.BLL.DTOs.Identity;
using Kudurru.DAL.Enums;

namespace Kudurru.BLL.Validators.Identity;

public class UpdateUserRequestValidator : AbstractValidator<UpdateUserRequest>
{
    public UpdateUserRequestValidator()
    {
        RuleFor(u => u.Username)
            .NotEmpty().WithMessage("Username cannot be empty.")
            .MaximumLength(150).WithMessage("Username length must not exceed 150 characters long.")
            .When(u => u.Username != null);

        RuleFor(u => u.Email)
            .NotEmpty().WithMessage("Email cannot be empty.")
            .EmailAddress().WithMessage("Invalid email.")
            .MaximumLength(250).WithMessage("Email length must not exceed 250 characters long.")
            .When(u => u.Email != null);

        RuleFor(u => u.Role)
            .NotEmpty().WithMessage("Role cannot be empty.")
            .IsEnumName(typeof(UserRoles), caseSensitive: false)
            .WithMessage("Role is invalid. Allowed values are: User or Admin")
            .When(u => u.Role != null);
    }
}