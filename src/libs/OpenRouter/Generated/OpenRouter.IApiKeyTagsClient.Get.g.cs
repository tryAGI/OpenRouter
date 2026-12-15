#nullable enable

namespace OpenRouter
{
    public partial interface IApiKeyTagsClient
    {
        /// <summary>
        /// Get an API key tag key<br/>
        /// Get one defined API key tag key. Requires an organization-scoped management key. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="key">
        /// The tag key, as API keys carry it (for example `team` in `team:search`). Matched case-insensitively.<br/>
        /// Example: team
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.ApiKeyTagResponse> GetAsync(
            string key,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get an API key tag key<br/>
        /// Get one defined API key tag key. Requires an organization-scoped management key. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="key">
        /// The tag key, as API keys carry it (for example `team` in `team:search`). Matched case-insensitively.<br/>
        /// Example: team
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.ApiKeyTagResponse>> GetAsResponseAsync(
            string key,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}