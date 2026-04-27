using FluentValidation;
using MediatR;

namespace Ecommerce.Application.Common.Behaviors;

// This pipeline behavior runs before the request handler
// and validates the request using FluentValidation
public class ValidationBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        // If there are validators for this request
        if (_validators.Any())
        {
            var context = new ValidationContext<TRequest>(request);

            // Execute all validators
            var failures = _validators
                .Select(v => v.Validate(context))
                .SelectMany(result => result.Errors)
                .Where(error => error != null)
                .ToList();

            // If validation errors exist, throw exception
            if (failures.Any())
            {
                throw new ValidationException(failures);
            }
        }

        // Continue to the next behavior or handler
        return await next();
    }
}
