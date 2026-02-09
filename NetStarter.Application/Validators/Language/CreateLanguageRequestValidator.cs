using FluentValidation;
using NetStarter.Application.DTOs.Language;

namespace NetStarter.Application.Validators.Language;

public class CreateLanguageRequestValidator : AbstractValidator<CreateLanguageRequest>
{
    public CreateLanguageRequestValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Dil kodu boş olamaz.")
            .MaximumLength(10).WithMessage("Dil kodu en fazla 10 karakter olabilir.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Dil adı boş olamaz.")
            .MaximumLength(100).WithMessage("Dil adı en fazla 100 karakter olabilir.");
    }
}
