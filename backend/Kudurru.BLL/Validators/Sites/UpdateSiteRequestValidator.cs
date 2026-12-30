using FluentValidation;
using Kudurru.BLL.DTOs.Sites;

namespace Kudurru.BLL.Validators.Sites;

public class UpdateSiteRequestValidator : AbstractValidator<UpdateSiteRequest>
{
    public UpdateSiteRequestValidator()
    {
        RuleFor(s => s.Host)
            .NotEmpty().WithMessage("Host cannot be empty.")
            .MaximumLength(253).WithMessage("Host length must not exceed 253 characters long.")
            .When(s => s.Host != null);;
        
        RuleFor(s => s.Niche)
            .NotEmpty().WithMessage("Niche cannot be empty.")
            .MaximumLength(100).WithMessage("Niche length must not exceed 100 characters long.")
            .When(s => s.Niche != null);;
        
        RuleFor(s => s.Country)
            .NotEmpty().WithMessage("Country cannot be empty.")
            .MaximumLength(100).WithMessage("Country length must not exceed 100 characters long.")
            .When(s => s.Country != null);;
    }
}