
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ProductFeedbackValidationError
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ProductFeedbackValidationErrorCodeJsonConverter))]
        public global::OpenRouter.ProductFeedbackValidationErrorCode Code { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("detail")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Detail { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("doc_url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DocUrl { get; set; }

        /// <summary>
        /// Error data for BadRequestResponse<br/>
        /// Example: {"code":400,"message":"Invalid request parameters"}
        /// </summary>
        /// <example>{"code":400,"message":"Invalid request parameters"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("error")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.BadRequestResponseErrorData Error { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("errors")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::OpenRouter.ProductFeedbackValidationErrorError> Errors { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("example")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.ProductFeedbackRequest Example { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <default>false</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("retryable")]
        public bool Retryable { get; set; } = false;

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("title")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Title { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ProductFeedbackValidationError" /> class.
        /// </summary>
        /// <param name="detail"></param>
        /// <param name="docUrl"></param>
        /// <param name="error">
        /// Error data for BadRequestResponse<br/>
        /// Example: {"code":400,"message":"Invalid request parameters"}
        /// </param>
        /// <param name="errors"></param>
        /// <param name="example"></param>
        /// <param name="status"></param>
        /// <param name="title"></param>
        /// <param name="type"></param>
        /// <param name="code"></param>
        /// <param name="retryable"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ProductFeedbackValidationError(
            string detail,
            string docUrl,
            global::OpenRouter.BadRequestResponseErrorData error,
            global::System.Collections.Generic.IList<global::OpenRouter.ProductFeedbackValidationErrorError> errors,
            global::OpenRouter.ProductFeedbackRequest example,
            int status,
            string title,
            string type,
            global::OpenRouter.ProductFeedbackValidationErrorCode code,
            bool retryable = false)
        {
            this.Code = code;
            this.Detail = detail ?? throw new global::System.ArgumentNullException(nameof(detail));
            this.DocUrl = docUrl ?? throw new global::System.ArgumentNullException(nameof(docUrl));
            this.Error = error ?? throw new global::System.ArgumentNullException(nameof(error));
            this.Errors = errors ?? throw new global::System.ArgumentNullException(nameof(errors));
            this.Example = example ?? throw new global::System.ArgumentNullException(nameof(example));
            this.Retryable = retryable;
            this.Status = status;
            this.Title = title ?? throw new global::System.ArgumentNullException(nameof(title));
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProductFeedbackValidationError" /> class.
        /// </summary>
        public ProductFeedbackValidationError()
        {
        }

    }
}