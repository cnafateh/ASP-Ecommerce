using FluentValidation;

namespace Application.Carts.Commands.RemoveItemFromCart;

public class RemoveItemFromCartValidator : AbstractValidator<RemoveItemFromCartCommand>
{
    public RemoveItemFromCartValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty()
            .WithMessage("ProductId is required.");
    }
}
