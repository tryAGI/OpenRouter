#nullable enable

namespace OpenRouter
{
    public partial interface IImagesClient
    {
        /// <summary>
        /// Poll an image generation job<br/>
        /// Returns the status of an asynchronous image generation job started via `POST /images/jobs`, and its signed download URLs once it has completed
        /// </summary>
        /// <param name="jobId">
        /// Example: gen-img-1789480874-Ab3dEf9hIjKlMnOpQrSt
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.ImageGenerationJobResponse> GetJobAsync(
            string jobId,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Poll an image generation job<br/>
        /// Returns the status of an asynchronous image generation job started via `POST /images/jobs`, and its signed download URLs once it has completed
        /// </summary>
        /// <param name="jobId">
        /// Example: gen-img-1789480874-Ab3dEf9hIjKlMnOpQrSt
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.ImageGenerationJobResponse>> GetJobAsResponseAsync(
            string jobId,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}