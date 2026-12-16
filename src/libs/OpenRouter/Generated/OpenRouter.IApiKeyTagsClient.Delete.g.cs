#nullable enable

namespace OpenRouter
{
    public partial interface IApiKeyTagsClient
    {
        /// <summary>
        /// Delete an API key tag key<br/>
        /// Delete a defined tag key. This also removes the tag from every API key that carries it and from the required tag keys of the organization and every workspace. Deleting the last defined key while a policy requires tags and allows only defined keys returns 400. Requires an organization-scoped management key that can update organization settings and every API key. Deleting a key that a workspace requires also needs permission to update the settings of every workspace, and returns 403 without it. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="key">
        /// The tag key, as API keys carry it (for example `team` in `team:search`). Matched case-insensitively.<br/>
        /// Example: team
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.DeleteApiKeyTagResponse> DeleteAsync(
            string key,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete an API key tag key<br/>
        /// Delete a defined tag key. This also removes the tag from every API key that carries it and from the required tag keys of the organization and every workspace. Deleting the last defined key while a policy requires tags and allows only defined keys returns 400. Requires an organization-scoped management key that can update organization settings and every API key. Deleting a key that a workspace requires also needs permission to update the settings of every workspace, and returns 403 without it. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="key">
        /// The tag key, as API keys carry it (for example `team` in `team:search`). Matched case-insensitively.<br/>
        /// Example: team
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.DeleteApiKeyTagResponse>> DeleteAsResponseAsync(
            string key,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}