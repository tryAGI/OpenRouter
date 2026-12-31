#nullable enable

namespace OpenRouter
{
    public partial interface IPrivateProvidersClient
    {
        /// <summary>
        /// Update a private provider<br/>
        /// Update a private provider’s display name or base URL. The name and slug cannot change, and the data policy is fixed by OpenRouter, so a body with no editable field is rejected (400). [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="slug">
        /// Example: acme
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.UpdatePrivateProviderResponse> UpdateAsync(
            string slug,

            global::OpenRouter.UpdatePrivateProviderRequest request,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a private provider<br/>
        /// Update a private provider’s display name or base URL. The name and slug cannot change, and the data policy is fixed by OpenRouter, so a body with no editable field is rejected (400). [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="slug">
        /// Example: acme
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.UpdatePrivateProviderResponse>> UpdateAsResponseAsync(
            string slug,

            global::OpenRouter.UpdatePrivateProviderRequest request,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a private provider<br/>
        /// Update a private provider’s display name or base URL. The name and slug cannot change, and the data policy is fixed by OpenRouter, so a body with no editable field is rejected (400). [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="slug">
        /// Example: acme
        /// </param>
        /// <param name="baseUrl">
        /// HTTPS base URL of an OpenAI-compatible API, used by private endpoints under this provider that set no URL of their own. Without it, each endpoint must set its own. Private, internal, metadata and OpenRouter hosts are rejected.<br/>
        /// Example: https://inference.example.com/v1
        /// </param>
        /// <param name="displayName">
        /// Example: Acme
        /// </param>
        /// <param name="extraUpstreamHeaders">
        /// Fixed headers sent on every request to this provider, including endpoint validation, such as an integration or tenant ID. Values are not treated as secrets, so never put a credential or personal data here. An update replaces the whole set, and an empty object clears it. Changing the set clears the validation of the endpoints under this provider. Credential, transport and OpenRouter headers are rejected. Responses never return this field.<br/>
        /// Example: {"X-Tenant-Id":"acme-prod"}
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.UpdatePrivateProviderResponse> UpdateAsync(
            string slug,
            string? baseUrl = default,
            string? displayName = default,
            global::System.Collections.Generic.Dictionary<string, string>? extraUpstreamHeaders = default,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}