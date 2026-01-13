namespace BloomTalent.Application.Identity.Interfaces
{
    /// <summary>
    /// Interface defining the contract for external authentication services (e.g., Google SSO).
    /// This service is responsible for validating external credentials and generating internal access tokens.
    /// </summary>
    public interface IAuthenticationService
    {
        /// <summary>
        /// Validates an external token (e.g., a JWT from a third-party provider) asynchronously.
        /// </summary>
        /// <param name="token">The external token string to be validated.</param>
        /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
        /// <returns>
        /// A <see cref="Task"/> representing the asynchronous operation, containing a tuple:
        /// (<c>email</c>: string, the authenticated user's email; <c>isValid</c>: bool, indicating validation success).
        /// </returns>
        Task<(string email, bool isValid)> ValidateExternalTokenAsync(string token, CancellationToken cancellationToken = default);

        /// <summary>
        /// Generates a unique, short-lived access token (typically a GUID) for specific, unauthenticated access (e.g., Candidate QCM access).
        /// </summary>
        /// <returns>A unique <see cref="Guid"/> representing the generated access token.</returns>
        Guid GenerateAccessToken();
    }
}
