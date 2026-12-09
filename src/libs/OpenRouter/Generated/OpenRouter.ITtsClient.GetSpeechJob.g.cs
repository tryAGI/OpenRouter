#nullable enable

namespace OpenRouter
{
    public partial interface ITtsClient
    {
        /// <summary>
        /// Poll a speech generation job<br/>
        /// Returns the status of an asynchronous speech generation job started via `POST /audio/speech/jobs`, and its signed download URL once completed when the caller is authorized to read the job’s generated audio content. Management keys and workspace members without content access receive status only (without `url` or `expires_at`); downloading audio requires an authorized inference key or session.
        /// </summary>
        /// <param name="jobId">
        /// Example: gen-tts-1789480874-Ab3dEf9hIjKlMnOpQrSt
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.SpeechGenerationJobResponse> GetSpeechJobAsync(
            string jobId,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Poll a speech generation job<br/>
        /// Returns the status of an asynchronous speech generation job started via `POST /audio/speech/jobs`, and its signed download URL once completed when the caller is authorized to read the job’s generated audio content. Management keys and workspace members without content access receive status only (without `url` or `expires_at`); downloading audio requires an authorized inference key or session.
        /// </summary>
        /// <param name="jobId">
        /// Example: gen-tts-1789480874-Ab3dEf9hIjKlMnOpQrSt
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.SpeechGenerationJobResponse>> GetSpeechJobAsResponseAsync(
            string jobId,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}