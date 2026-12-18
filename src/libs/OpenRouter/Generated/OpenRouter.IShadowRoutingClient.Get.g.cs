#nullable enable

namespace OpenRouter
{
    public partial interface IShadowRoutingClient
    {
        /// <summary>
        /// Get a shadow rule<br/>
        /// Get a shadow rule by its `id`. Enterprise private beta. Accounts without access receive 403. Requires an organization [management key](/docs/guides/overview/auth/management-api-keys) with `shadow_rules:read`, `private_endpoints:read` and `byok:read`.
        /// </summary>
        /// <param name="id">
        /// The shadow rule ID.<br/>
        /// Example: 019a3b2c-1d4e-7f60-8a9b-0c1d2e3f4a5b
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.ShadowRuleResponse> GetAsync(
            global::System.Guid id,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a shadow rule<br/>
        /// Get a shadow rule by its `id`. Enterprise private beta. Accounts without access receive 403. Requires an organization [management key](/docs/guides/overview/auth/management-api-keys) with `shadow_rules:read`, `private_endpoints:read` and `byok:read`.
        /// </summary>
        /// <param name="id">
        /// The shadow rule ID.<br/>
        /// Example: 019a3b2c-1d4e-7f60-8a9b-0c1d2e3f4a5b
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.ShadowRuleResponse>> GetAsResponseAsync(
            global::System.Guid id,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}