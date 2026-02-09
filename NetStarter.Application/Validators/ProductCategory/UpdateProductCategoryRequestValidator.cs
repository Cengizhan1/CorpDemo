using FluentValidation;
using NetStarter.Application.DTOs.ProductCategory;

namespace NetStarter.Application.Validators.ProductCategory;

public class UpdateProductCategoryRequestValidator : AbstractValidator<UpdateProductCategoryRequest>
{
    public UpdateProductCategoryRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Kategori adı boş olamaz.")
            .MaximumLength(200).WithMessage("Kategori adı en fazla 200 karakter olabilir.");

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("Açıklama en fazla 2000 karakter olabilir.");

        RuleFor(x => x.DescriptionShort)
            .MaximumLength(500).WithMessage("Kısa açıklama en fazla 500 karakter olabilir.");
    }
}
