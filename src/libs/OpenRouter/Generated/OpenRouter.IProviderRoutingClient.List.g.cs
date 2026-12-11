#nullable enable

namespace OpenRouter
{
    public partial interface IProviderRoutingClient
    {
        /// <summary>
        /// List provider routing configurations<br/>
        /// List saved routing configurations that your management key can access. Each configuration sets provider order, traffic splits, and request override rules for one workspace. Enterprise private beta feature. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.ListProviderRoutingConfigsResponse> ListAsync(
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List provider routing configurations<br/>
        /// List saved routing configurations that your management key can access. Each configuration sets provider order, traffic splits, and request override rules for one workspace. Enterprise private beta feature. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.ListProviderRoutingConfigsResponse>> ListAsResponseAsync(
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}