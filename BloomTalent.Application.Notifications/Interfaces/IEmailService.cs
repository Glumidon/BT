namespace BloomTalent.Application.Notifications.Interfaces
{
    /// <summary>
    /// Interface for abstracting the actual email sending service.
    /// This contract decouples the application logic from the specific email provider implementation (e.g., SendGrid, Mailgun, SMTP).
    /// </summary>
    public interface IEmailService
    {
        /// <summary>
        /// Sends an email asynchronously.
        /// </summary>
        /// <param name="recipientEmail">The email address of the recipient.</param>
        /// <param name="subject">The subject line of the email.</param>
        /// <param name="body">The HTML or plain text body content of the email.</param>
        /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        Task SendEmailAsync(string recipientEmail, string subject, string body, CancellationToken cancellationToken = default);
    }
}
