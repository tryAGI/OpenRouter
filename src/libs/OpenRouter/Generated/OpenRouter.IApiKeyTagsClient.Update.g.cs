#nullable enable

namespace OpenRouter
{
    public partial interface IApiKeyTagsClient
    {
        /// <summary>
        /// Update an API key tag key<br/>
        /// Update a defined tag key's lock or approved values. Omitted fields keep their value. Existing API key tags are not changed. Requires an organization-scoped management key. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="key">
        /// The tag key, as API keys carry it (for example `team` in `team:search`). Matched case-insensitively.<br/>
        /// Example: team
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.ApiKeyTagResponse> UpdateAsync(
            string key,

            global::OpenRouter.UpdateApiKeyTagRequest request,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update an API key tag key<br/>
        /// Update a defined tag key's lock or approved values. Omitted fields keep their value. Existing API key tags are not changed. Requires an organization-scoped management key. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="key">
        /// The tag key, as API keys carry it (for example `team` in `team:search`). Matched case-insensitively.<br/>
        /// Example: team
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.ApiKeyTagResponse>> UpdateAsResponseAsync(
            string key,

            global::OpenRouter.UpdateApiKeyTagRequest request,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update an API key tag key<br/>
        /// Update a defined tag key's lock or approved values. Omitted fields keep their value. Existing API key tags are not changed. Requires an organization-scoped management key. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="key">
        /// The tag key, as API keys carry it (for example `team` in `team:search`). Matched case-insensitively.<br/>
        /// Example: team
        /// </param>
        /// <param name="allowedValues">
        /// Approved values for the key, at most 100. Replaces the stored list as a whole.<br/>
        /// Example: [ads, infra, search]
        /// </param>
        /// <param name="isValuesLocked">
        /// When true, members may give this key only a value from `allowed_values`. Locking a key applies across the whole organization.<br/>
        /// Example: true
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.ApiKeyTagResponse> UpdateAsync(
            string key,
            global::System.Collections.Generic.IList<string>? allowedValues = default,
            bool? isValuesLocked = default,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}