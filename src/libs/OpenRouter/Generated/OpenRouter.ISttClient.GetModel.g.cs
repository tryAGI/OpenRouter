#nullable enable

namespace OpenRouter
{
    public partial interface ISttClient
    {
        /// <summary>
        /// Get a speech-to-text model<br/>
        /// Returns a speech-to-text model with each endpoint's own typed members.
        /// </summary>
        /// <param name="author">
        /// Model author/organization<br/>
        /// Example: openai
        /// </param>
        /// <param name="slug">
        /// Model slug<br/>
        /// Example: whisper-1
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.TranscriptionModel> GetModelAsync(
            string author,
            string slug,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a speech-to-text model<br/>
        /// Returns a speech-to-text model with each endpoint's own typed members.
        /// </summary>
        /// <param name="author">
        /// Model author/organization<br/>
        /// Example: openai
        /// </param>
        /// <param name="slug">
        /// Model slug<br/>
        /// Example: whisper-1
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.TranscriptionModel>> GetModelAsResponseAsync(
            string author,
            string slug,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}