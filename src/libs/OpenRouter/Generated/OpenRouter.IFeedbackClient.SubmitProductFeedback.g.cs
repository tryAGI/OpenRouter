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
        /// <param name="actual"></param>
        /// <param name="details">
        /// No secrets/PII.
        /// </param>
        /// <param name="expected"></param>
        /// <param name="impact"></param>
        /// <param name="otherType">
        /// A custom category of one to three words after trimming.
        /// </param>
        /// <param name="source">
        /// The surface the feedback came from; defaults to api.<br/>
        /// Default Value: api
        /// </param>
        /// <param name="submissionId">
        /// Idempotency UUID
        /// </param>
        /// <param name="summary"></param>
        /// <param name="task"></param>
        /// <param name="tool"></param>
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