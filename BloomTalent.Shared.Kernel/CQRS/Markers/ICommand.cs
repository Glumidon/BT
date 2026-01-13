namespace BloomTalent.Shared.Kernel.CQRS;

/// <summary>
/// Defines a marker interface for a command, representing an intent to change the system's state (Write-side of CQRS).
/// Commands do not return a result.
/// </summary>
public interface ICommand
{
}

/// <summary>
/// Defines a marker interface for a command that expects a result of type <typeparamref name="TResult"/>.
/// </summary>
/// <typeparam name="TResult">The expected result type upon successful command execution.</typeparam>
public interface ICommand<out TResult> : ICommand
{
}