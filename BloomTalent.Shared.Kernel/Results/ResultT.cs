using BloomTalent.Shared.Kernel.Errors;

namespace BloomTalent.Shared.Kernel.Results;

/// <summary>
/// Represents the outcome of an operation with a specific return value on success.
/// </summary>
/// <typeparam name="TValue">The type of the successful result value.</typeparam>
public record Result<TValue> : Result
{
    private readonly TValue _value;

    /// <summary>
    /// Gets the value on success. Throws if accessed on failure.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown if the result is a failure.</exception>
    public TValue Value
    {
        get
        {
            // We keep the exception to maintain strictness and discourage developers from ignoring IsFailure check
            if (IsFailure) throw new InvalidOperationException("Cannot access value on a failed result.");

            return _value;
        }
    }

    /// <summary>
    /// Private constructor for success. Initializes the result with the success value.
    /// </summary>
    private Result(TValue value) : base(true, Error.None)
    {
        _value = value;
    }

    /// <summary>
    /// Private constructor for failure. Initializes the result with the error.
    /// </summary>
    private Result(Error error) : base(false, error)
    {
        // The _value remains uninitialized (or default(TValue)), which is irrelevant for a failure result.
        _value = default!; // Use default! to satisfy the compiler while maintaining readonly
    }

    /// <summary>
    /// Creates a success result with the specified value.
    /// </summary>
    public static Result<TValue> Success(TValue value) => new(value);

    /// <summary>
    /// Creates a failure result with the specified error.
    /// </summary>
    public new static Result<TValue> Failure(Error error) => new(error);

    /// <summary>
    /// Allows implicit conversion of a <typeparamref name="TValue"/> to a successful <see cref="Result{TValue}"/>.
    /// </summary>
    public static implicit operator Result<TValue>(TValue value) => Success(value);

    /// <summary>
    /// Allows implicit conversion of an <see cref="Error"/> to a failed <see cref="Result{TValue}"/>.
    /// </summary>
    public static implicit operator Result<TValue>(Error error) => Failure(error);
}