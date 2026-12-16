#nullable enable

namespace OpenRouter
{
    public partial interface IObservabilityClient
    {
        /// <summary>
        /// Update an observability destination<br/>
        /// Update an existing observability destination. Only the fields provided in the request body are updated. Enabling a disabled destination returns 400 if the workspace is at or above its limit for enabled destinations. A workspace-scoped management key only reaches destinations in its own workspace; any other `id` returns 404. Changing `config` of a destination that sends the member's email turns that email off: an organization admin, or the owner of a personal account, can turn it back on in the dashboard. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="id">
        /// The destination ID (UUID).<br/>
        /// Example: 99999999-aaaa-bbbb-cccc-dddddddddddd
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.UpdateObservabilityDestinationResponse> UpdateAsync(
            global::System.Guid id,

            global::OpenRouter.UpdateObservabilityDestinationRequest request,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update an observability destination<br/>
        /// Update an existing observability destination. Only the fields provided in the request body are updated. Enabling a disabled destination returns 400 if the workspace is at or above its limit for enabled destinations. A workspace-scoped management key only reaches destinations in its own workspace; any other `id` returns 404. Changing `config` of a destination that sends the member's email turns that email off: an organization admin, or the owner of a personal account, can turn it back on in the dashboard. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="id">
        /// The destination ID (UUID).<br/>
        /// Example: 99999999-aaaa-bbbb-cccc-dddddddddddd
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.UpdateObservabilityDestinationResponse>> UpdateAsResponseAsync(
            global::System.Guid id,

            global::OpenRouter.UpdateObservabilityDestinationRequest request,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update an observability destination<br/>
        /// Update an existing observability destination. Only the fields provided in the request body are updated. Enabling a disabled destination returns 400 if the workspace is at or above its limit for enabled destinations. A workspace-scoped management key only reaches destinations in its own workspace; any other `id` returns 404. Changing `config` of a destination that sends the member's email turns that email off: an organization admin, or the owner of a personal account, can turn it back on in the dashboard. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="id">
        /// The destination ID (UUID).<br/>
        /// Example: 99999999-aaaa-bbbb-cccc-dddddddddddd
        /// </param>
        /// <param name="apiKeyHashes">
        /// Optional allowlist of OpenRouter API key hashes. `null` clears the filter (all keys). Omitting leaves the current value. Must contain at least one hash if provided. Every hash must belong to an API key in the destination's workspace; any other hash returns 400. A hash the destination already lists is kept even if that key has since moved to another workspace, so an already-listed hash can always be written back.<br/>
        /// Example: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="broadcastGenerationCost">
        /// Whether to include cost and billing generation metadata.<br/>
        /// Example: false
        /// </param>
        /// <param name="broadcastGenerationCostAllocation">
        /// Beta. When true, include openrouter_cost_allocation: per-token-kind usage and cost, sent only when they reconcile with the billed cost.<br/>
        /// Example: false
        /// </param>
        /// <param name="broadcastGenerationIdentity">
        /// Whether to include identity generation metadata.<br/>
        /// Example: false
        /// </param>
        /// <param name="broadcastGenerationRequestContext">
        /// Whether to include request-context generation metadata.<br/>
        /// Example: false
        /// </param>
        /// <param name="config">
        /// Provider-specific configuration fields to update. Masked values are ignored; unset fields keep their current value; `null` clears a field so its default applies.<br/>
        /// Example: {"baseUrl":"https://us.cloud.langfuse.com","publicKey":"pk-l...EfGh","secretKey":"sk-l...AbCd"}
        /// </param>
        /// <param name="enabled">
        /// Whether the destination is enabled.<br/>
        /// Example: true
        /// </param>
        /// <param name="filterRules"></param>
        /// <param name="name">
        /// Human-readable name for the destination.<br/>
        /// Example: Production Langfuse
        /// </param>
        /// <param name="privacyMode">
        /// When true, request/response bodies are not forwarded — only metadata.<br/>
        /// Example: false
        /// </param>
        /// <param name="regions">
        /// Data regions this destination applies to. `eu` is accepted as an alias for `europe` and normalizes to `europe`. Omitting this field keeps the current value; it cannot be cleared.<br/>
        /// Example: [global]
        /// </param>
        /// <param name="samplingRate">
        /// Sampling rate between 0.0001 and 1 (1 = 100%).<br/>
        /// Example: 1
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.UpdateObservabilityDestinationResponse> UpdateAsync(
            global::System.Guid id,
            global::System.Collections.Generic.IList<string>? apiKeyHashes = default,
            bool? broadcastGenerationCost = default,
            bool? broadcastGenerationCostAllocation = default,
            bool? broadcastGenerationIdentity = default,
            bool? broadcastGenerationRequestContext = default,
            object? config = default,
            bool? enabled = default,
            global::OpenRouter.AllOf<global::OpenRouter.ObservabilityFilterRulesConfigNullable, object>? filterRules = default,
            string? name = default,
            bool? privacyMode = default,
            global::System.Collections.Generic.IList<global::OpenRouter.ObservabilityDataRegionInput>? regions = default,
            double? samplingRate = default,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}