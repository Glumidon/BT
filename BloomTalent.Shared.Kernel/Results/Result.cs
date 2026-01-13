using BloomTalent.Shared.Kernel.Errors;

namespace BloomTalent.Shared.Kernel.Results;

/// <summary>
/// Represents the outcome of an operation, which can be either a success or a failure,
/// using the <see cref="Error"/> record for rich error context.
/// </summary>
public record Result
{
    /// <summary>
    /// Gets a value indicating whether the operation was successful.
    /// </summary>
    public bool IsSuccess { get; }

    /// <summary>
    /// Gets the error if the operation failed. <see cref="Error.None"/> if successful.
    /// </summary>
    public Error Error { get; }

    /// <summary>
    /// Gets a value indicating whether the operation failed.
    /// </summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>
    /// Private constructor to enforce creation via static factory methods.
    /// </summary>
    protected private Result(bool isSuccess, Error error)
    {
        // Enforce the invariant rule: Success results must have Error.None, Failure must have a defined error.
        if ((isSuccess && error != Error.None) || (!isSuccess && error == Error.None))
        {
            throw new InvalidOperationException("Invalid Result creation. Use appropriate factory methods.");
        }

        IsSuccess = isSuccess;
        Error = error;
    }

    /// <summary>
    /// Creates a success result.
    /// </summary>
    /// <returns>A new <see cref="Result"/> instance representing success.</returns>
    public static Result Success() => new(true, Error.None);

    /// <summary>
    /// Creates a failure result with an associated error.
    /// </summary>
    /// <param name="error">The error record describing the failure.</param>
    /// <returns>A new <see cref="Result"/> instance representing failure.</returns>
    public static Result Failure(Error error) => new(false, error);
}