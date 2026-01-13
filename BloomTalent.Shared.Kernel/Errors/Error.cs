namespace BloomTalent.Shared.Kernel.Errors;

/// <summary>
/// Represents a standardized error structure for the application.
/// Used within the Result pattern to convey failure information explicitly.
/// </summary>
/// <param name="Code">A short, unique code identifying the error (e.g., "Request.NotFound", "User.Unauthorized").</param>
/// <param name="Message">A detailed, human-readable description of the error.</param>
public record Error(string Code, string Message)
{
    // A standard, generic error for common failure scenarios (e.g., unexpected nulls).
    public static readonly Error None = new(string.Empty, string.Empty);

    // Error indicating a resource was not found.
    public static readonly Error NotFound = new("General.NotFound", "The requested resource was not found.");

    // Error indicating insufficient permissions.
    public static readonly Error Unauthorized = new("General.Unauthorized", "You are not authorized to perform this action.");
}