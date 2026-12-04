#nullable enable

namespace OpenRouter
{
    public partial interface IApiKeysClient
    {
        /// <summary>
        /// List API keys<br/>
        /// List all API keys for the authenticated user. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="includeDisabled">
        /// Whether to include disabled API keys in the response<br/>
        /// Example: false
        /// </param>
        /// <param name="includeExpired">
        /// Whether to include expired API keys in the response. Expired keys are excluded by default and returned only when this is true.<br/>
        /// Example: false
        /// </param>
        /// <param name="offset">
        /// Number of API keys to skip for pagination<br/>
        /// Example: 0
        /// </param>
        /// <param name="workspaceId">
        /// Filter API keys by workspace ID. By default an organization-scoped management key gets the default workspace; a workspace-scoped management key always gets its own workspace and cannot list another.<br/>
        /// Example: 0df9e665-d932-5740-b2c7-b52af166bc11
        /// </param>
        /// <param name="tag">
        /// Only return API keys with this tag: `team` matches the tag key with any value, `team:billing` that exact value (case-insensitive).<br/>
        /// Example: team:billing
        /// </param>
        /// <param name="creatorUserId">
        /// Only return API keys created by this user ID (the `creator_user_id` on each key). Requires a management key that can view key creators.<br/>
        /// Example: user_2dHFtVWx2n56w6HkM0000000000
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.ListResponse> ListAsync(
            bool? includeDisabled = default,
            bool? includeExpired = default,
            int? offset = default,
            global::System.Guid? workspaceId = default,
            string? tag = default,
            string? creatorUserId = default,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List API keys<br/>
        /// List all API keys for the authenticated user. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="includeDisabled">
        /// Whether to include disabled API keys in the response<br/>
        /// Example: false
        /// </param>
        /// <param name="includeExpired">
        /// Whether to include expired API keys in the response. Expired keys are excluded by default and returned only when this is true.<br/>
        /// Example: false
        /// </param>
        /// <param name="offset">
        /// Number of API keys to skip for pagination<br/>
        /// Example: 0
        /// </param>
        /// <param name="workspaceId">
        /// Filter API keys by workspace ID. By default an organization-scoped management key gets the default workspace; a workspace-scoped management key always gets its own workspace and cannot list another.<br/>
        /// Example: 0df9e665-d932-5740-b2c7-b52af166bc11
        /// </param>
        /// <param name="tag">
        /// Only return API keys with this tag: `team` matches the tag key with any value, `team:billing` that exact value (case-insensitive).<br/>
        /// Example: team:billing
        /// </param>
        /// <param name="creatorUserId">
        /// Only return API keys created by this user ID (the `creator_user_id` on each key). Requires a management key that can view key creators.<br/>
        /// Example: user_2dHFtVWx2n56w6HkM0000000000
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.ListResponse>> ListAsResponseAsync(
            bool? includeDisabled = default,
            bool? includeExpired = default,
            int? offset = default,
            global::System.Guid? workspaceId = default,
            string? tag = default,
            string? creatorUserId = default,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}