using FluentValidation;
using Kudurru.BLL.DTOs.Tables;

namespace Kudurru.BLL.Validators.Tables;

public class CreateTableRequestValidator : AbstractValidator<CreateTableRequest>
{
    public CreateTableRequestValidator()
    {
        RuleFor(t => t.Name)
            .NotEmpty().WithMessage("Name cannot be empty.")
            .MaximumLength(100).WithMessage("Name length must not exceed 100 characters long.");
    }
}