using FluentValidation.Results;

namespace BloomTalent.Application.Core.Interfaces
{
    /// <summary>
    /// Contract for a generic validation service using FluentValidation's result object.
    /// Tous les Commandes et Queries doivent avoir un validateur associé.
    /// </summary>
    /// <typeparam name="T">The object to validate (Command or Query).</typeparam>
    public interface IValidator<T>
    {
        /// <summary>
        /// Executes validation rules against the object asynchronously.
        /// </summary>
        /// <param name="instance">The object (Command or Query) to be validated.</param>
        /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{ValidationResult}"/> representing the asynchronous validation operation, containing the result of the validation.</returns>
        Task<ValidationResult> ValidateAsync(T instance, CancellationToken cancellationToken = default);
    }
}
