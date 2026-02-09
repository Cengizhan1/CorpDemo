using FluentValidation;
using NetStarter.Application.DTOs.Tag;

namespace NetStarter.Application.Validators.Tag;

public class CreateTagRequestValidator : AbstractValidator<CreateTagRequest>
{
    public CreateTagRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Tag adı boş olamaz.")
            .MaximumLength(100).WithMessage("Tag adı en fazla 100 karakter olabilir.");

        RuleFor(x => x.ModuleType)
            .IsInEnum().WithMessage("Geçerli bir modül tipi seçiniz.");
    }
}
