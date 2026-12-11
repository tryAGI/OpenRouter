#nullable enable

namespace OpenRouter
{
    public partial interface IProviderRoutingClient
    {
        /// <summary>
        /// Create or update a workspace provider routing configuration<br/>
        /// Create or partially update the routing configuration for a workspace. Omitted fields keep their current value, and null clears a section. At least one section (default, models, or request_overrides) must remain, or the request returns 400. Use DELETE to delete the whole configuration where allowed. Send updated_at from a prior read to enforce optimistic concurrency. Enterprise private beta feature. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="workspaceId">
        /// Workspace ID (UUID) or workspace slug<br/>
        /// Example: 550e8400-e29b-41d4-a716-446655440000
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.ProviderRoutingConfigResponse> UpdateAsync(
            string workspaceId,

            global::OpenRouter.UpdateProviderRoutingConfigRequest request,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create or update a workspace provider routing configuration<br/>
        /// Create or partially update the routing configuration for a workspace. Omitted fields keep their current value, and null clears a section. At least one section (default, models, or request_overrides) must remain, or the request returns 400. Use DELETE to delete the whole configuration where allowed. Send updated_at from a prior read to enforce optimistic concurrency. Enterprise private beta feature. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="workspaceId">
        /// Workspace ID (UUID) or workspace slug<br/>
        /// Example: 550e8400-e29b-41d4-a716-446655440000
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.ProviderRoutingConfigResponse>> UpdateAsResponseAsync(
            string workspaceId,

            global::OpenRouter.UpdateProviderRoutingConfigRequest request,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create or update a workspace provider routing configuration<br/>
        /// Create or partially update the routing configuration for a workspace. Omitted fields keep their current value, and null clears a section. At least one section (default, models, or request_overrides) must remain, or the request returns 400. Use DELETE to delete the whole configuration where allowed. Send updated_at from a prior read to enforce optimistic concurrency. Enterprise private beta feature. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="workspaceId">
        /// Workspace ID (UUID) or workspace slug<br/>
        /// Example: 550e8400-e29b-41d4-a716-446655440000
        /// </param>
        /// <param name="default">
        /// Ordered default provider list and optional traffic splits. Each list holds at most 8 routes (counting every split member), and split shares must total 100. Omit to keep the current value. Send null to clear.
        /// </param>
        /// <param name="models">
        /// Per-model provider lists keyed by model permaslug. Each list holds at most 8 routes (counting every split member), and split shares must total 100. Replaces the entire models map when sent. Omit to keep the current value. Send null to clear all per-model lists.
        /// </param>
        /// <param name="requestOverrides">
        /// Rules for client routing overrides. Replaces the entire request_overrides object when sent. Omit to keep the current value. Send null to clear.
        /// </param>
        /// <param name="updatedAt">
        /// Optional concurrency timestamp from a prior read. When sent, the update returns 409 Conflict if the stored configuration changed.<br/>
        /// Example: 2026-04-02T15:30:00.000Z
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.ProviderRoutingConfigResponse> UpdateAsync(
            string workspaceId,
            global::System.Collections.Generic.IList<global::OpenRouter.AnyOf<global::OpenRouter.UpdateProviderRoutingConfigRequestDefaultItemVariant1, global::OpenRouter.UpdateProviderRoutingConfigRequestDefaultItemVariant2>>? @default = default,
            global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.IList<global::OpenRouter.AnyOf<global::OpenRouter.UpdateProviderRoutingConfigRequestModelVariant1, global::OpenRouter.UpdateProviderRoutingConfigRequestModelVariant2>>>? models = default,
            global::OpenRouter.UpdateProviderRoutingConfigRequestRequestOverrides? requestOverrides = default,
            global::System.DateTime? updatedAt = default,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}