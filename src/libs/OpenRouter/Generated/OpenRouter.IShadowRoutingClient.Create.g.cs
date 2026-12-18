#nullable enable

namespace OpenRouter
{
    public partial interface IShadowRoutingClient
    {
        /// <summary>
        /// Create a shadow rule<br/>
        /// Create a shadow rule that copies the traffic `source_model` serves in a workspace to one pinned target. The workspace must have a shadow key, and its mode must allow shadow traffic (HIPAA workspaces refuse it). A workspace holds at most 20 rules; a 21st returns 409. A target the workspace cannot use, including an endpoint its data policy refuses (see `ineligibility_reasons` on the targets list), returns 400. Copies start only once shadow routing is enabled for your account. Enterprise private beta. Accounts without access receive 403. Requires an organization [management key](/docs/guides/overview/auth/management-api-keys) with `shadow_rules:write`, `private_endpoints:read` and `byok:read`.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.ShadowRuleResponse> CreateAsync(

            global::OpenRouter.CreateShadowRuleRequest request,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a shadow rule<br/>
        /// Create a shadow rule that copies the traffic `source_model` serves in a workspace to one pinned target. The workspace must have a shadow key, and its mode must allow shadow traffic (HIPAA workspaces refuse it). A workspace holds at most 20 rules; a 21st returns 409. A target the workspace cannot use, including an endpoint its data policy refuses (see `ineligibility_reasons` on the targets list), returns 400. Copies start only once shadow routing is enabled for your account. Enterprise private beta. Accounts without access receive 403. Requires an organization [management key](/docs/guides/overview/auth/management-api-keys) with `shadow_rules:write`, `private_endpoints:read` and `byok:read`.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.ShadowRuleResponse>> CreateAsResponseAsync(

            global::OpenRouter.CreateShadowRuleRequest request,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a shadow rule<br/>
        /// Create a shadow rule that copies the traffic `source_model` serves in a workspace to one pinned target. The workspace must have a shadow key, and its mode must allow shadow traffic (HIPAA workspaces refuse it). A workspace holds at most 20 rules; a 21st returns 409. A target the workspace cannot use, including an endpoint its data policy refuses (see `ineligibility_reasons` on the targets list), returns 400. Copies start only once shadow routing is enabled for your account. Enterprise private beta. Accounts without access receive 403. Requires an organization [management key](/docs/guides/overview/auth/management-api-keys) with `shadow_rules:write`, `private_endpoints:read` and `byok:read`.
        /// </summary>
        /// <param name="enabled">
        /// Whether the rule copies traffic. A paused rule keeps its settings. Defaults to `true`.<br/>
        /// Default Value: true<br/>
        /// Example: true
        /// </param>
        /// <param name="samplePercent">
        /// The sampling percentage for matching traffic. Requests are bucketed by resolved session ID, then by conversation ID when available, otherwise sampled individually. `null` and `100` copy every matching request. Defaults to `null`.<br/>
        /// Example: 10
        /// </param>
        /// <param name="sourceModel">
        /// The model whose requests are copied: a request matches when the first model the router resolves for it is this one. A model variant permaslug: the `canonical_slug` of a model in `GET /api/v1/models`, followed by the variant suffix of its `id` for a variant such as `:free`. Stored and returned exactly as sent; slugs and aliases are rejected, not resolved. Fixed at creation.<br/>
        /// Example: anthropic/claude-opus-5.5-20260921
        /// </param>
        /// <param name="targetByokKeyId">
        /// The BYOK credential (`id` from `/api/v1/byok`) every copy is pinned to, with no fallback. Exactly one of this and `target_endpoint_id` is set.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464<br/>
        /// Example: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="targetEndpointId">
        /// The endpoint every copy is pinned to, with no fallback: a private endpoint granted to your organization or a public endpoint, as listed by `GET /api/v1/routing/shadow-rules/targets`. Exactly one of this and `target_byok_key_id` is set.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464<br/>
        /// Example: 7f1e2d3c-4b5a-4c6d-8e7f-901234567890
        /// </param>
        /// <param name="targetModel">
        /// The model each copy runs. `null` runs the copy on `source_model`. A model variant permaslug: the `canonical_slug` of a model in `GET /api/v1/models`, followed by the variant suffix of its `id` for a variant such as `:free`. Stored and returned exactly as sent; slugs and aliases are rejected, not resolved. Defaults to `null`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464<br/>
        /// Example: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="workspaceId">
        /// The workspace whose traffic the rule copies. Fixed at creation: a rule cannot move between workspaces.<br/>
        /// Example: 550e8400-e29b-41d4-a716-446655440000
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.ShadowRuleResponse> CreateAsync(
            string sourceModel,
            global::System.Guid workspaceId,
            bool? enabled = default,
            int? samplePercent = default,
            global::System.Guid? targetByokKeyId = default,
            global::System.Guid? targetEndpointId = default,
            string? targetModel = default,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}