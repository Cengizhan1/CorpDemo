using FluentValidation;
using NetStarter.Application.DTOs.Project;

namespace NetStarter.Application.Validators.Project;

public class CreateProjectRequestValidator : AbstractValidator<CreateProjectRequest>
{
    public CreateProjectRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Proje adı boş olamaz.")
            .MaximumLength(300).WithMessage("Proje adı en fazla 300 karakter olabilir.");

        RuleFor(x => x.Description)
            .MaximumLength(5000).WithMessage("Açıklama en fazla 5000 karakter olabilir.");

        RuleFor(x => x.DescriptionShort)
            .MaximumLength(500).WithMessage("Kısa açıklama en fazla 500 karakter olabilir.");
    }
}
