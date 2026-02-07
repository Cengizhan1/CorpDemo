using FluentValidation;
using NetStarter.Application.DTOs.SampleEntity;

namespace NetStarter.Application.Validators.SampleEntity;

public class CreateSampleEntityRequestValidator : AbstractValidator<CreateSampleEntityRequest>
{
    public CreateSampleEntityRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Ad alanı boş olamaz.")
            .MaximumLength(200).WithMessage("Ad alanı en fazla 200 karakter olabilir.");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Açıklama alanı en fazla 1000 karakter olabilir.");
    }
}
