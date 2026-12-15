#nullable enable

namespace OpenRouter
{
    public partial interface IApiKeyTagsClient
    {
        /// <summary>
        /// Define an API key tag key<br/>
        /// Define a tag key for the whole organization, optionally locking it to approved values. Defining a key that already exists returns 409. Requires an organization-scoped management key. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.ApiKeyTagResponse> CreateAsync(

            global::OpenRouter.CreateApiKeyTagRequest request,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Define an API key tag key<br/>
        /// Define a tag key for the whole organization, optionally locking it to approved values. Defining a key that already exists returns 409. Requires an organization-scoped management key. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.ApiKeyTagResponse>> CreateAsResponseAsync(

            global::OpenRouter.CreateApiKeyTagRequest request,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Define an API key tag key<br/>
        /// Define a tag key for the whole organization, optionally locking it to approved values. Defining a key that already exists returns 409. Requires an organization-scoped management key. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="allowedValues">
        /// Approved values for the key, at most 100. Replaces the stored list as a whole.<br/>
        /// Default Value: []<br/>
        /// Example: [ads, infra, search]
        /// </param>
        /// <param name="isValuesLocked">
        /// When true, members may give this key only a value from `allowed_values`. Locking a key applies across the whole organization. Defaults to false.<br/>
        /// Default Value: false<br/>
        /// Example: true
        /// </param>
        /// <param name="key">
        /// The tag key, as API keys carry it (for example `team` in `team:search`). Matched case-insensitively. Must not consist only of periods, so the key works as a URL path segment.<br/>
        /// Example: team
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.ApiKeyTagResponse> CreateAsync(
            string key,
            global::System.Collections.Generic.IList<string>? allowedValues = default,
            bool? isValuesLocked = default,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}