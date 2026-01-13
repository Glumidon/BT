using BloomTalent.Application.Core.Interfaces.TinyMediator;
using BloomTalent.Shared.Kernel.Results;
using System.Reflection;

namespace BloomTalent.Api.Services
{
    /// <summary>
    /// Custom implementation of the IMediator interface using the built-in .NET Service Provider.
    /// This acts as the command bus to dispatch Commands and Queries to the appropriate Handlers,
    /// triggering the validation pipeline automatically via DI composition.
    /// </summary>
    public class Mediator : IMediator
    {
        private readonly IServiceProvider _serviceProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="Mediator"/> class.
        /// </summary>
        /// <param name="serviceProvider">The .NET dependency injection service provider.</param>
        public Mediator(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        /// <inheritdoc />
        /// <remarks>The resolved ICommandHandler will automatically be wrapped by the ValidationCommandHandlerDecorator.</remarks>
        public async Task<Result> SendAsync<TCommand>(TCommand command, CancellationToken cancellationToken = default)
            where TCommand : ICommand
        {
            // Resolve the specific ICommandHandler<TCommand>.
            // Due to DI setup (Scrutor.Decorate), this resolved service will be the ValidationDecorator,
            // which then calls the actual business logic handler.
            var handler = _serviceProvider.GetRequiredService<ICommandHandler<TCommand>>();

            return await handler.HandleAsync(command, cancellationToken);
        }

        /// <inheritdoc />
        public async Task<Result<TResponse>> QueryAsync<TQuery, TResponse>(TQuery query, CancellationToken cancellationToken = default)
            where TQuery : IQuery<TResponse>
        {
            // Resolve the specific IQueryHandler<TQuery, TResponse>.
            // Note: We currently don't have a ValidationDecorator for Queries, but it can be added later.
            var handler = _serviceProvider.GetRequiredService<IQueryHandler<TQuery, TResponse>>();

            return await handler.HandleAsync(query, cancellationToken);
        }

        /// <inheritdoc />
        public async Task<Result<TResponse>> SendAsync<TResponse>(ICommand<TResponse> command, CancellationToken cancellationToken = default)
        {
            Type commandType = command.GetType();
            Type handlerTypeDefinition = typeof(ICommandHandler<,>);
            Type handlerType = handlerTypeDefinition.MakeGenericType(commandType, typeof(TResponse));

            // 1. Résoudre le handler
            object? handler = _serviceProvider.GetService(handlerType);

            if (handler is null)
                return Result<TResponse>.Failure($"No handler found for command type {commandType.Name} returning {typeof(TResponse).Name}.");

            // 2. Trouver la méthode HandleAsync()
            // On utilise GetMethod() avec BindingFlags pour chercher la méthode instance publique du type d'interface réel.
            var handleMethod = handlerType.GetMethod(
                "HandleAsync",
                BindingFlags.Public | BindingFlags.Instance,
                null,
                [commandType, typeof(CancellationToken)],
                null
            );

            if (handleMethod is null)
                return Result<TResponse>.Failure($"HandleAsync method not found on handler type {handler.GetType().Name}.");

            // 3. Invoquer HandleAsync(command, cancellationToken)
            // L'invocation retourne un Task<Result<TResponse>>
            Task<Result<TResponse>> taskResult = (Task<Result<TResponse>>)handleMethod.Invoke(handler, new object[] { command, cancellationToken })!;

            return await taskResult;
        }
    }
}
