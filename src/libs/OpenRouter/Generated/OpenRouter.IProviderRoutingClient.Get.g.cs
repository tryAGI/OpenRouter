#nullable enable

namespace OpenRouter
{
    public partial interface IProviderRoutingClient
    {
        /// <summary>
        /// Get a workspace provider routing configuration<br/>
        /// Get the saved routing configuration for a workspace. The response includes provider order, traffic splits, request override rules, and catalog warnings. Enterprise private beta feature. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="workspaceId">
        /// Workspace ID (UUID) or workspace slug<br/>
        /// Example: 550e8400-e29b-41d4-a716-446655440000
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.ProviderRoutingConfigResponse> GetAsync(
            string workspaceId,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a workspace provider routing configuration<br/>
        /// Get the saved routing configuration for a workspace. The response includes provider order, traffic splits, request override rules, and catalog warnings. Enterprise private beta feature. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="workspaceId">
        /// Workspace ID (UUID) or workspace slug<br/>
        /// Example: 550e8400-e29b-41d4-a716-446655440000
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.ProviderRoutingConfigResponse>> GetAsResponseAsync(
            string workspaceId,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}