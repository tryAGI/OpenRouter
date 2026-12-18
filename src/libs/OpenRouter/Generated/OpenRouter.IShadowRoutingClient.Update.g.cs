#nullable enable

namespace OpenRouter
{
    public partial interface IShadowRoutingClient
    {
        /// <summary>
        /// Update a shadow rule<br/>
        /// Update a shadow rule by its `id`. Omitted fields keep their value and `null` clears a nullable field; a field equal to its stored value is not a change. `workspace_id` and `source_model` are fixed at creation and return 400 when they differ. Editing the target, `target_model` or `sample_percent`, and resuming a paused rule, need the same workspace shadow key and mode as creating one. Pausing (`enabled: false`) is always allowed. Enterprise private beta. Accounts without access receive 403. Requires an organization [management key](/docs/guides/overview/auth/management-api-keys) with `shadow_rules:write`, `private_endpoints:read` and `byok:read`.
        /// </summary>
        /// <param name="id">
        /// The shadow rule ID.<br/>
        /// Example: 019a3b2c-1d4e-7f60-8a9b-0c1d2e3f4a5b
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.ShadowRuleResponse> UpdateAsync(
            global::System.Guid id,

            global::OpenRouter.UpdateShadowRuleRequest request,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a shadow rule<br/>
        /// Update a shadow rule by its `id`. Omitted fields keep their value and `null` clears a nullable field; a field equal to its stored value is not a change. `workspace_id` and `source_model` are fixed at creation and return 400 when they differ. Editing the target, `target_model` or `sample_percent`, and resuming a paused rule, need the same workspace shadow key and mode as creating one. Pausing (`enabled: false`) is always allowed. Enterprise private beta. Accounts without access receive 403. Requires an organization [management key](/docs/guides/overview/auth/management-api-keys) with `shadow_rules:write`, `private_endpoints:read` and `byok:read`.
        /// </summary>
        /// <param name="id">
        /// The shadow rule ID.<br/>
        /// Example: 019a3b2c-1d4e-7f60-8a9b-0c1d2e3f4a5b
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.ShadowRuleResponse>> UpdateAsResponseAsync(
            global::System.Guid id,

            global::OpenRouter.UpdateShadowRuleRequest request,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a shadow rule<br/>
        /// Update a shadow rule by its `id`. Omitted fields keep their value and `null` clears a nullable field; a field equal to its stored value is not a change. `workspace_id` and `source_model` are fixed at creation and return 400 when they differ. Editing the target, `target_model` or `sample_percent`, and resuming a paused rule, need the same workspace shadow key and mode as creating one. Pausing (`enabled: false`) is always allowed. Enterprise private beta. Accounts without access receive 403. Requires an organization [management key](/docs/guides/overview/auth/management-api-keys) with `shadow_rules:write`, `private_endpoints:read` and `byok:read`.
        /// </summary>
        /// <param name="id">
        /// The shadow rule ID.<br/>
        /// Example: 019a3b2c-1d4e-7f60-8a9b-0c1d2e3f4a5b
        /// </param>
        /// <param name="enabled">
        /// Whether the rule copies traffic. A paused rule keeps its settings. Omit to keep the stored value.<br/>
        /// Example: false
        /// </param>
        /// <param name="samplePercent">
        /// The sampling percentage for matching traffic. Requests are bucketed by resolved session ID, then by conversation ID when available, otherwise sampled individually. `null` and `100` copy every matching request. Omit to keep the stored value; `null` copies every matching request.<br/>
        /// Example: 10
        /// </param>
        /// <param name="sourceModel">
        /// The model whose requests are copied: a request matches when the first model the router resolves for it is this one. A model variant permaslug: the `canonical_slug` of a model in `GET /api/v1/models`, followed by the variant suffix of its `id` for a variant such as `:free`. Stored and returned exactly as sent; slugs and aliases are rejected, not resolved. Fixed at creation. Accepted only when equal to the stored value.<br/>
        /// Example: anthropic/claude-opus-5.5-20260921
        /// </param>
        /// <param name="targetByokKeyId">
        /// The BYOK credential (`id` from `/api/v1/byok`) every copy is pinned to, with no fallback. Exactly one of this and `target_endpoint_id` is set. Omit to keep the stored value. Switching to an endpoint sends this as `null` with `target_endpoint_id`.<br/>
        /// Example: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="targetEndpointId">
        /// The endpoint every copy is pinned to, with no fallback: a private endpoint granted to your organization or a public endpoint, as listed by `GET /api/v1/routing/shadow-rules/targets`. Exactly one of this and `target_byok_key_id` is set. Omit to keep the stored value. Switching to a BYOK credential sends this as `null` with `target_byok_key_id`.<br/>
        /// Example: 7f1e2d3c-4b5a-4c6d-8e7f-901234567890
        /// </param>
        /// <param name="targetModel">
        /// The model each copy runs. `null` runs the copy on `source_model`. A model variant permaslug: the `canonical_slug` of a model in `GET /api/v1/models`, followed by the variant suffix of its `id` for a variant such as `:free`. Stored and returned exactly as sent; slugs and aliases are rejected, not resolved. Omit to keep the stored value; `null` clears it.<br/>
        /// Example: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="workspaceId">
        /// The workspace whose traffic the rule copies. Fixed at creation: a rule cannot move between workspaces. Accepted only when equal to the stored value.<br/>
        /// Example: 550e8400-e29b-41d4-a716-446655440000
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.ShadowRuleResponse> UpdateAsync(
            global::System.Guid id,
            bool? enabled = default,
            int? samplePercent = default,
            string? sourceModel = default,
            global::System.Guid? targetByokKeyId = default,
            global::System.Guid? targetEndpointId = default,
            string? targetModel = default,
            global::System.Guid? workspaceId = default,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}