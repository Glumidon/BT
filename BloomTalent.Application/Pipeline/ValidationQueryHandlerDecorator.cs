using BloomTalent.Shared.Kernel.Results;
using BloomTalent.Application.Core.Interfaces;
using BloomTalent.Application.Core.Interfaces.TinyMediator;

namespace BloomTalent.Application.Core.Pipeline
{
    /// <summary>
    /// Decorator that automatically executes validation before a Query is processed by its Handler.
    /// This ensures that input parameters are valid before querying the system.
    /// </summary>
    /// <typeparam name="TQuery">The query to be validated and processed.</typeparam>
    /// <typeparam name="TResponse">The expected response type of the query.</typeparam>
    public class ValidationQueryHandlerDecorator<TQuery, TResponse> : IQueryHandler<TQuery, TResponse>
        where TQuery : IQuery<TResponse>
    {
        private readonly IQueryHandler<TQuery, TResponse> _decoratedHandler;
        private readonly IValidator<TQuery> _validator;

        /// <summary>
        /// Initializes a new instance of the <see cref="ValidationQueryHandlerDecorator{TQuery, TResponse}"/> class.
        /// </summary>
        /// <param name="decoratedHandler">The actual query handler to be executed after successful validation.</param>
        /// <param name="validator">The FluentValidation validator responsible for validating the query.</param>
        public ValidationQueryHandlerDecorator(
            IQueryHandler<TQuery, TResponse> decoratedHandler,
            IValidator<TQuery> validator)
        {
            _decoratedHandler = decoratedHandler;
            _validator = validator;
        }

        /// <summary>
        /// Validates the query asynchronously, and if valid, delegates the execution to the decorated handler.
        /// </summary>
        /// <param name="query">The query instance to validate and handle.</param>
        /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{Result{TResponse}}"/> representing the asynchronous operation, containing the query result. Throws a <see cref="FluentValidation.ValidationException"/> on validation failure.</returns>
        public async Task<Result<TResponse>> HandleAsync(TQuery query, CancellationToken cancellationToken = default)
        {
            // 1. Execute Validation
            var validationResult = await _validator.ValidateAsync(query, cancellationToken);

            if (!validationResult.IsValid)
            {
                // 2. Aggregate errors and throw a dedicated exception
                var errors = validationResult.Errors.Select(e => e.ErrorMessage);
                var errorSummary = string.Join(" | ", errors);

                // Nous utilisons une exception d'infrastructure pour indiquer un problème de validation
                throw new FluentValidation.ValidationException("One or more validation failures have occurred: " + errorSummary);
            }

            // 3. If valid, call the actual Handler
            return await _decoratedHandler.HandleAsync(query, cancellationToken);
        }
    }
}
