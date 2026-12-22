
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ProductFeedbackBadRequest
    {
        /// <summary>
        /// For field validation errors, this is validation_failed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        public string? Code { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("detail")]
        public string? Detail { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("doc_url")]
        public string? DocUrl { get; set; }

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
        public global::System.Collections.Generic.IList<global::OpenRouter.ProductFeedbackBadRequestError>? Errors { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("example")]
        public global::OpenRouter.ProductFeedbackRequest? Example { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("retryable")]
        public bool? Retryable { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        public int? Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("title")]
        public string? Title { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string? Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ProductFeedbackBadRequest" /> class.
        /// </summary>
        /// <param name="error">
        /// Error data for BadRequestResponse<br/>
        /// Example: {"code":400,"message":"Invalid request parameters"}
        /// </param>
        /// <param name="code">
        /// For field validation errors, this is validation_failed.
        /// </param>
        /// <param name="detail"></param>
        /// <param name="docUrl"></param>
        /// <param name="errors"></param>
        /// <param name="example"></param>
        /// <param name="retryable"></param>
        /// <param name="status"></param>
        /// <param name="title"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ProductFeedbackBadRequest(
            global::OpenRouter.BadRequestResponseErrorData error,
            string? code,
            string? detail,
            string? docUrl,
            global::System.Collections.Generic.IList<global::OpenRouter.ProductFeedbackBadRequestError>? errors,
            global::OpenRouter.ProductFeedbackRequest? example,
            bool? retryable,
            int? status,
            string? title,
            string? type)
        {
            this.Code = code;
            this.Detail = detail;
            this.DocUrl = docUrl;
            this.Error = error ?? throw new global::System.ArgumentNullException(nameof(error));
            this.Errors = errors;
            this.Example = example;
            this.Retryable = retryable;
            this.Status = status;
            this.Title = title;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProductFeedbackBadRequest" /> class.
        /// </summary>
        public ProductFeedbackBadRequest()
        {
        }

    }
}