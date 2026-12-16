#nullable enable

namespace OpenRouter
{
    public partial interface ICreditsClient
    {
        /// <summary>
        /// Get remaining credits<br/>
        /// Get total credits purchased and used for the authenticated user, along with active grant totals when present. Organization accounts require a management key or a key created by an organization admin. [API key](/docs/api-reference/authentication) required.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.GetCreditsResponse> GetCreditsAsync(
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get remaining credits<br/>
        /// Get total credits purchased and used for the authenticated user, along with active grant totals when present. Organization accounts require a management key or a key created by an organization admin. [API key](/docs/api-reference/authentication) required.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.GetCreditsResponse>> GetCreditsAsResponseAsync(
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}