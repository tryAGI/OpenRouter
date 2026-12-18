#nullable enable

namespace OpenRouter
{
    public partial interface IShadowRoutingClient
    {
        /// <summary>
        /// List shadow rules<br/>
        /// List a workspace's shadow rules, oldest first. A workspace holds at most 20 rules. Enterprise private beta. Accounts without access receive 403. Requires an organization [management key](/docs/guides/overview/auth/management-api-keys) with `shadow_rules:read`, `private_endpoints:read` and `byok:read`.
        /// </summary>
        /// <param name="workspaceId">
        /// The workspace whose rules are listed.<br/>
        /// Example: 550e8400-e29b-41d4-a716-446655440000
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.ListShadowRulesResponse> ListAsync(
            global::System.Guid workspaceId,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List shadow rules<br/>
        /// List a workspace's shadow rules, oldest first. A workspace holds at most 20 rules. Enterprise private beta. Accounts without access receive 403. Requires an organization [management key](/docs/guides/overview/auth/management-api-keys) with `shadow_rules:read`, `private_endpoints:read` and `byok:read`.
        /// </summary>
        /// <param name="workspaceId">
        /// The workspace whose rules are listed.<br/>
        /// Example: 550e8400-e29b-41d4-a716-446655440000
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.ListShadowRulesResponse>> ListAsResponseAsync(
            global::System.Guid workspaceId,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}