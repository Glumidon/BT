namespace BloomTalent.Application.Core.Interfaces
{
    /// <summary>
    /// Defines the contract for application-wide structured logging.
    /// This abstraction decouples application logic from the concrete logging implementation (e.g., Serilog, NLog).
    /// </summary>
    public interface ILogger<T>
    {
        /// <summary>
        /// Logs an informational message.
        /// </summary>
        /// <param name="message">The message to log.</param>
        /// <param name="args">Optional arguments for structured logging.</param>
        void LogInformation(string message, params object[] args);

        /// <summary>
        /// Logs a warning message.
        /// </summary>
        /// <param name="message">The message to log.</param>
        /// <param name="args">Optional arguments for structured logging.</param>
        void LogWarning(string message, params object[] args);

        /// <summary>
        /// Logs an error message, including exception details.
        /// </summary>
        /// <param name="exception">The exception associated with the error.</param>
        /// <param name="message">The message to log.</param>
        /// <param name="args">Optional arguments for structured logging.</param>
        void LogError(Exception exception, string message, params object[] args);
    }
}
