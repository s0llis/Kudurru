using FluentValidation;
using Kudurru.BLL.DTOs.Tables;

namespace Kudurru.BLL.Validators.Tables;

public class UpdateTableRequestValidator : AbstractValidator<UpdateTableRequest>
{
    public UpdateTableRequestValidator()
    {
        RuleFor(t => t.Name)
            .NotEmpty().WithMessage("Name cannot be empty.")
            .MaximumLength(100).WithMessage("Name length must not exceed 100 characters long.");
    }
}