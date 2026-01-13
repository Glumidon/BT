using BloomTalent.Shared.Kernel.Results;
using BloomTalent.Application.Core.Interfaces;
using BloomTalent.Application.Core.Interfaces.TinyMediator;

namespace BloomTalent.Application.Core.Pipeline
{
    /// <summary> 
    /// Decorator that automatically executes validation before a Command is processed by its Handler. 
    /// This pattern ensures that validation logic is applied consistently to all commands without polluting the Handler logic.
    /// </summary> 
    /// <typeparam name="TCommand">The command to be validated and processed.</typeparam>
    public class ValidationCommandHandlerDecorator<TCommand> : ICommandHandler<TCommand>
        where TCommand : ICommand
    {
        private readonly ICommandHandler<TCommand> _decoratedHandler;
        private readonly IValidator<TCommand> _validator;

        /// <summary>
        /// Initializes a new instance of the <see cref="ValidationCommandHandlerDecorator{TCommand}"/> class.
        /// </summary>
        /// <param name="decoratedHandler">The actual command handler to be executed after successful validation.</param>
        /// <param name="validator">The FluentValidation validator responsible for validating the command.</param>
        public ValidationCommandHandlerDecorator(
            ICommandHandler<TCommand> decoratedHandler,
            IValidator<TCommand> validator)
        {
            _decoratedHandler = decoratedHandler;
            _validator = validator;
        }

        /// <summary>
        /// Validates the command asynchronously, and if valid, delegates the execution to the decorated handler.
        /// </summary>
        /// <param name="command">The command instance to validate and handle.</param>
        /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{Result}"/> representing the asynchronous operation. Throws a <see cref="FluentValidation.ValidationException"/> on validation failure.</returns>
        public async Task<Result> HandleAsync(TCommand command, CancellationToken cancellationToken = default)
        {
            // 1. Execute Validation 
            var validationResult = await _validator.ValidateAsync(command, cancellationToken);

            if (!validationResult.IsValid)
            {
                // 2. Aggregate errors and throw a dedicated exception 
                var errors = validationResult.Errors.Select(e => e.ErrorMessage);
                var errorSummary = string.Join(" | ", errors);

                // Nous utilisons une exception d'infrastructure pour indiquer un problème de validation 
                throw new FluentValidation.ValidationException("One or more validation failures have occurred: " + errorSummary);
            }

            // 3. If valid, call the actual Handler
            return await _decoratedHandler.HandleAsync(command, cancellationToken);
        }
    }
}
