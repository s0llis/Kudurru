using FluentValidation;
using Kudurru.BLL.DTOs.Sites;

namespace Kudurru.BLL.Validators.Sites;

public class UpdateSiteRequestValidator : AbstractValidator<UpdateSiteRequest>
{
    public UpdateSiteRequestValidator()
    {
        RuleFor(s => s.Host)
            .MaximumLength(500).WithMessage("Host length must not exceed 500 characters long.");
        
        RuleFor(s => s.Niche)
            .MaximumLength(100).WithMessage("Niche length must not exceed 100 characters long.");
        
        RuleFor(s => s.Country)
            .MaximumLength(100).WithMessage("Country length must not exceed 100 characters long.");
    }
}