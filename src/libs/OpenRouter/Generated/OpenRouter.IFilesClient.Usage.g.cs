#nullable enable

namespace OpenRouter
{
    public partial interface IFilesClient
    {
        /// <summary>
        /// Get storage usage<br/>
        /// Reports how many bytes the authenticating entity stores in OpenRouter storage, against its cap. The cap is shared by every workspace of the entity.
        /// </summary>
        /// <param name="workspaceId">
        /// Workspace to scope the request to. Defaults to the caller’s default workspace.<br/>
        /// Example: a103d8b6-42f0-4e50-9a3c-bf41e2c3c1a7
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.GetFilesUsageResponse> UsageAsync(
            global::System.Guid? workspaceId = default,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get storage usage<br/>
        /// Reports how many bytes the authenticating entity stores in OpenRouter storage, against its cap. The cap is shared by every workspace of the entity.
        /// </summary>
        /// <param name="workspaceId">
        /// Workspace to scope the request to. Defaults to the caller’s default workspace.<br/>
        /// Example: a103d8b6-42f0-4e50-9a3c-bf41e2c3c1a7
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.GetFilesUsageResponse>> UsageAsResponseAsync(
            global::System.Guid? workspaceId = default,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}