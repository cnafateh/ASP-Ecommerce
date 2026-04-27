using FluentValidation;

namespace Ecommerce.Application.Products.Commands.CreateProduct;

public class CreateProductCommandValidator
    : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("نام محصول نباید خالی باشد.")
            .MaximumLength(100).WithMessage("نام محصول نمی‌تواند بیشتر از 100 کاراکتر باشد.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("توضیحات نباید خالی باشد.")
            .MaximumLength(500).WithMessage("توضیحات نمی‌تواند بیشتر از 500 کاراکتر باشد.");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("قیمت باید بزرگ‌تر از صفر باشد.");

        RuleFor(x => x.Stock)
            .GreaterThanOrEqualTo(0).WithMessage("موجودی نمی‌تواند منفی باشد.");
    }
}
