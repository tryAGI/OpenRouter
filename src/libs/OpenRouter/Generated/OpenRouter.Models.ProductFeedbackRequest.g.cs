
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ProductFeedbackRequest
    {
        /// <summary>
        /// What happened instead. Up to 500 characters after trimming.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("actual")]
        public string? Actual { get; set; }

        /// <summary>
        /// Explain what happened without including secrets or personal data. Placeholders such as "test" or "n/a" are rejected. Up to 2180 characters after trimming.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("details")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Details { get; set; }

        /// <summary>
        /// What you expected to happen. Up to 500 characters after trimming.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expected")]
        public string? Expected { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("impact")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ProductFeedbackRequestImpactJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.ProductFeedbackRequestImpact Impact { get; set; }

        /// <summary>
        /// A custom category of one to three whitespace-separated words after trimming. Up to 40 characters after trimming.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("other_type")]
        public string? OtherType { get; set; }

        /// <summary>
        /// The surface the feedback came from; defaults to api.<br/>
        /// Default Value: api
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ProductFeedbackRequestSourceJsonConverter))]
        public global::OpenRouter.ProductFeedbackRequestSource? Source { get; set; }

        /// <summary>
        /// Idempotency UUID
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("submission_id")]
        public global::System.Guid? SubmissionId { get; set; }

        /// <summary>
        /// Summarize your feedback. Placeholders such as "test" or "n/a" are rejected. Up to 300 characters after trimming.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("summary")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Summary { get; set; }

        /// <summary>
        /// What you were trying to do. Up to 300 characters after trimming.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("task")]
        public string? Task { get; set; }

        /// <summary>
        /// A tool name or API path, up to 120 characters after trimming.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool")]
        public string? Tool { get; set; }

        /// <summary>
        /// Use ori for Ori feedback. Other or omitted topics go to general product review.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("topic")]
        public string? Topic { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ProductFeedbackRequestTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.ProductFeedbackRequestType Type { get; set; }

        /// <summary>
        /// Legacy explicit consent flag
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_consented")]
        public bool? UserConsented { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ProductFeedbackRequest" /> class.
        /// </summary>
        /// <param name="details">
        /// Explain what happened without including secrets or personal data. Placeholders such as "test" or "n/a" are rejected. Up to 2180 characters after trimming.
        /// </param>
        /// <param name="impact"></param>
        /// <param name="summary">
        /// Summarize your feedback. Placeholders such as "test" or "n/a" are rejected. Up to 300 characters after trimming.
        /// </param>
        /// <param name="type"></param>
        /// <param name="actual">
        /// What happened instead. Up to 500 characters after trimming.
        /// </param>
        /// <param name="expected">
        /// What you expected to happen. Up to 500 characters after trimming.
        /// </param>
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
        /// <param name="task">
        /// What you were trying to do. Up to 300 characters after trimming.
        /// </param>
        /// <param name="tool">
        /// A tool name or API path, up to 120 characters after trimming.
        /// </param>
        /// <param name="topic">
        /// Use ori for Ori feedback. Other or omitted topics go to general product review.
        /// </param>
        /// <param name="userConsented">
        /// Legacy explicit consent flag
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ProductFeedbackRequest(
            string details,
            global::OpenRouter.ProductFeedbackRequestImpact impact,
            string summary,
            global::OpenRouter.ProductFeedbackRequestType type,
            string? actual,
            string? expected,
            string? otherType,
            global::OpenRouter.ProductFeedbackRequestSource? source,
            global::System.Guid? submissionId,
            string? task,
            string? tool,
            string? topic,
            bool? userConsented)
        {
            this.Actual = actual;
            this.Details = details ?? throw new global::System.ArgumentNullException(nameof(details));
            this.Expected = expected;
            this.Impact = impact;
            this.OtherType = otherType;
            this.Source = source;
            this.SubmissionId = submissionId;
            this.Summary = summary ?? throw new global::System.ArgumentNullException(nameof(summary));
            this.Task = task;
            this.Tool = tool;
            this.Topic = topic;
            this.Type = type;
            this.UserConsented = userConsented;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProductFeedbackRequest" /> class.
        /// </summary>
        public ProductFeedbackRequest()
        {
        }

    }
}