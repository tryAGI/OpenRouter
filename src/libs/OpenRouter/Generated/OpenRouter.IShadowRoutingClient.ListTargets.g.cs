#nullable enable

namespace OpenRouter
{
    public partial interface IShadowRoutingClient
    {
        /// <summary>
        /// List shadow rule targets<br/>
        /// List the endpoints and BYOK credentials a workspace's shadow rules may pin copies to, by the same eligibility rule writes enforce. Each endpoint lists the reasons the workspace's data policy refuses its copies there, empty when a rule can pin it. Pass `model` to include the public endpoints serving it. Enterprise private beta. Accounts without access receive 403. Requires an organization [management key](/docs/guides/overview/auth/management-api-keys) with `shadow_rules:read`, `private_endpoints:read` and `byok:read`.
        /// </summary>
        /// <param name="workspaceId">
        /// The workspace whose rules would pin the targets.<br/>
        /// Example: 550e8400-e29b-41d4-a716-446655440000
        /// </param>
        /// <param name="model">
        /// Also list the public endpoints serving this model. A model variant permaslug: the `canonical_slug` of a model in `GET /api/v1/models`, followed by the variant suffix of its `id` for a variant such as `:free`. Stored and returned exactly as sent; slugs and aliases are rejected, not resolved.<br/>
        /// Example: anthropic/claude-opus-5.5-20260921
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.ListShadowRuleTargetsResponse> ListTargetsAsync(
            global::System.Guid workspaceId,
            string? model = default,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List shadow rule targets<br/>
        /// List the endpoints and BYOK credentials a workspace's shadow rules may pin copies to, by the same eligibility rule writes enforce. Each endpoint lists the reasons the workspace's data policy refuses its copies there, empty when a rule can pin it. Pass `model` to include the public endpoints serving it. Enterprise private beta. Accounts without access receive 403. Requires an organization [management key](/docs/guides/overview/auth/management-api-keys) with `shadow_rules:read`, `private_endpoints:read` and `byok:read`.
        /// </summary>
        /// <param name="workspaceId">
        /// The workspace whose rules would pin the targets.<br/>
        /// Example: 550e8400-e29b-41d4-a716-446655440000
        /// </param>
        /// <param name="model">
        /// Also list the public endpoints serving this model. A model variant permaslug: the `canonical_slug` of a model in `GET /api/v1/models`, followed by the variant suffix of its `id` for a variant such as `:free`. Stored and returned exactly as sent; slugs and aliases are rejected, not resolved.<br/>
        /// Example: anthropic/claude-opus-5.5-20260921
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.ListShadowRuleTargetsResponse>> ListTargetsAsResponseAsync(
            global::System.Guid workspaceId,
            string? model = default,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}