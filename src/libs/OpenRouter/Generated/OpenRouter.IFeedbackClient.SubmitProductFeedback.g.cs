#nullable enable

namespace OpenRouter
{
    public partial interface IFeedbackClient
    {
        /// <summary>
        /// Submit product feedback<br/>
        /// Send feedback about OpenRouter. No API key is required. You can include a personal API key to associate the report with your account. HIPAA workspaces are not supported. Do not include personal data, patient information, or secrets. If you retry the same report, reuse its `submission_id`.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.ProductFeedbackReceipt> SubmitProductFeedbackAsync(

            global::OpenRouter.ProductFeedbackRequest request,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Submit product feedback<br/>
        /// Send feedback about OpenRouter. No API key is required. You can include a personal API key to associate the report with your account. HIPAA workspaces are not supported. Do not include personal data, patient information, or secrets. If you retry the same report, reuse its `submission_id`.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.ProductFeedbackReceipt>> SubmitProductFeedbackAsResponseAsync(

            global::OpenRouter.ProductFeedbackRequest request,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Submit product feedback<br/>
        /// Send feedback about OpenRouter. No API key is required. You can include a personal API key to associate the report with your account. HIPAA workspaces are not supported. Do not include personal data, patient information, or secrets. If you retry the same report, reuse its `submission_id`.
        /// </summary>
        /// <param name="actual">
        /// What happened instead. Up to 500 characters after trimming.
        /// </param>
        /// <param name="details">
        /// Explain what happened without including secrets or personal data. Placeholders such as "test" or "n/a" are rejected. Up to 2180 characters after trimming.
        /// </param>
        /// <param name="expected">
        /// What you expected to happen. Up to 500 characters after trimming.
        /// </param>
        /// <param name="impact"></param>
        /// <param name="otherType">
        /// A custom category of one to three whitespace-separated words after trimming. Up to 40 characters after trimming.
        /// </param>
        /// <param name="source">
        /// The surface the feedback came from; defaults to api.<br/>
        /// Default Value: api
        /// </param>
        /// <param name="submissionId">
        /// Idempotency UUID
        /// </param>
        /// <param name="summary">
        /// Summarize your feedback. Placeholders such as "test" or "n/a" are rejected. Up to 300 characters after trimming.
        /// </param>
        /// <param name="task">
        /// What you were trying to do. Up to 300 characters after trimming.
        /// </param>
        /// <param name="tool">
        /// A tool name or API path, up to 120 characters after trimming.
        /// </param>
        /// <param name="topic">
        /// Use ori for Ori feedback. Other or omitted topics go to general product review.
        /// </param>
        /// <param name="type"></param>
        /// <param name="userConsented">
        /// Legacy explicit consent flag
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.ProductFeedbackReceipt> SubmitProductFeedbackAsync(
            string details,
            global::OpenRouter.ProductFeedbackRequestImpact impact,
            string summary,
            global::OpenRouter.ProductFeedbackRequestType type,
            string? actual = default,
            string? expected = default,
            string? otherType = default,
            global::OpenRouter.ProductFeedbackRequestSource? source = default,
            global::System.Guid? submissionId = default,
            string? task = default,
            string? tool = default,
            string? topic = default,
            bool? userConsented = default,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}