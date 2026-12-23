#nullable enable

namespace OpenRouter
{
    public partial interface IInternsClient
    {
        /// <summary>
        /// Replace an intern's icon<br/>
        /// Stores the request body as the icon of one visible intern. The image is PNG or JPEG, at most 1048576 bytes, between 512x512 and 2000x2000 pixels. Workspace members need permission to update the intern. An intern's own API key can change only its own icon. The icon is also pushed to the intern's Slack app. The API key selects the caller, workspace and visible interns. An intern's own API key sees only that intern: every other intern answers 404 `not_found` to it, and the collection answers 404 `key_not_allowed`. There is no default workspace fallback. Requests on regional hostnames such as `eu.openrouter.ai` are refused. [API key](/docs/api-reference/authentication) required.
        /// </summary>
        /// <param name="internId">
        /// ID of an intern visible to the authenticated API key.<br/>
        /// Example: 7c9e6679-7425-40de-944b-e07fc1f90ae7
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.InternIconUploadResponse> UpdateInternIconAsync(
            string internId,

            byte[] request,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Replace an intern's icon<br/>
        /// Stores the request body as the icon of one visible intern. The image is PNG or JPEG, at most 1048576 bytes, between 512x512 and 2000x2000 pixels. Workspace members need permission to update the intern. An intern's own API key can change only its own icon. The icon is also pushed to the intern's Slack app. The API key selects the caller, workspace and visible interns. An intern's own API key sees only that intern: every other intern answers 404 `not_found` to it, and the collection answers 404 `key_not_allowed`. There is no default workspace fallback. Requests on regional hostnames such as `eu.openrouter.ai` are refused. [API key](/docs/api-reference/authentication) required.
        /// </summary>
        /// <param name="internId">
        /// ID of an intern visible to the authenticated API key.<br/>
        /// Example: 7c9e6679-7425-40de-944b-e07fc1f90ae7
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.InternIconUploadResponse>> UpdateInternIconAsResponseAsync(
            string internId,

            byte[] request,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}