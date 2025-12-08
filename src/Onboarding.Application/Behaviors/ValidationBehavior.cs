using FluentValidation;
using MediatR;

namespace Onboarding.Application.Behaviors
{
    // A pipeline behavior that runs all registered validators for a request (Command/Query).
    public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
        {
            _validators = validators;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            if (_validators.Any())
            {
                var context = new ValidationContext<TRequest>(request);

                // Run all registered validators concurrently
                var validationResults = await Task.WhenAll(
                    _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

                // Aggregate all failures from all validators
                var failures = validationResults
                    .Where(r => r.Errors.Any())
                    .SelectMany(r => r.Errors)
                    .ToList();

                if (failures.Any())
                {
                    // Throw an exception with all validation errors (to be caught by API middleware)
                    throw new ValidationException(failures);
                }
            }

            // If valid, proceed to the next step in the pipeline (usually the Handler)
            return await next();
        }
    }
}