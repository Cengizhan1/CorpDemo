using FluentValidation;
using NetStarter.Application.DTOs.Gallery;

namespace NetStarter.Application.Validators.Gallery;

public class CreateGalleryRequestValidator : AbstractValidator<CreateGalleryRequest>
{
    public CreateGalleryRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Galeri adı boş olamaz.")
            .MaximumLength(300).WithMessage("Galeri adı en fazla 300 karakter olabilir.");

        RuleFor(x => x.Description)
            .MaximumLength(5000).WithMessage("Açıklama en fazla 5000 karakter olabilir.");

        RuleFor(x => x.DescriptionShort)
            .MaximumLength(500).WithMessage("Kısa açıklama en fazla 500 karakter olabilir.");
    }
}
