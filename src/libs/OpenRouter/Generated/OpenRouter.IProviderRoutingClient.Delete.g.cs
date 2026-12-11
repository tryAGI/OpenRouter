#nullable enable

namespace OpenRouter
{
    public partial interface IProviderRoutingClient
    {
        /// <summary>
        /// Delete a workspace provider routing configuration<br/>
        /// Delete the saved routing configuration for a workspace to restore default OpenRouter routing. Send updated_at as a query parameter to enforce optimistic concurrency. On restricted (HIPAA) workspaces, DELETE works only for configurations without request_overrides. If a restricted configuration contains request_overrides, clear provider lists in the workspace dashboard instead. Enterprise private beta feature. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="workspaceId">
        /// Workspace ID (UUID) or workspace slug<br/>
        /// Example: 550e8400-e29b-41d4-a716-446655440000
        /// </param>
        /// <param name="updatedAt">
        /// Optional concurrency timestamp from a prior read. When sent, the delete returns 409 Conflict if the stored configuration changed.<br/>
        /// Example: 2026-04-02T15:30:00.000Z
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.DeleteProviderRoutingConfigResponse> DeleteAsync(
            string workspaceId,
            global::System.DateTime? updatedAt = default,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete a workspace provider routing configuration<br/>
        /// Delete the saved routing configuration for a workspace to restore default OpenRouter routing. Send updated_at as a query parameter to enforce optimistic concurrency. On restricted (HIPAA) workspaces, DELETE works only for configurations without request_overrides. If a restricted configuration contains request_overrides, clear provider lists in the workspace dashboard instead. Enterprise private beta feature. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="workspaceId">
        /// Workspace ID (UUID) or workspace slug<br/>
        /// Example: 550e8400-e29b-41d4-a716-446655440000
        /// </param>
        /// <param name="updatedAt">
        /// Optional concurrency timestamp from a prior read. When sent, the delete returns 409 Conflict if the stored configuration changed.<br/>
        /// Example: 2026-04-02T15:30:00.000Z
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.DeleteProviderRoutingConfigResponse>> DeleteAsResponseAsync(
            string workspaceId,
            global::System.DateTime? updatedAt = default,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}