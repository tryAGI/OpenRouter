
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// An openrouter:web_fetch server tool output item<br/>
    /// Example: {"httpStatus":200,"id":"wf_tmp_abc123","status":"completed","title":"Example Domain","type":"openrouter:web_fetch","url":"https://example.com"}
    /// </summary>
    public sealed partial class OutputWebFetchServerToolItem
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        public string? Content { get; set; }

        /// <summary>
        /// The error message if the fetch failed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("error")]
        public string? Error { get; set; }

        /// <summary>
        /// The HTTP status code returned by the upstream URL fetch.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("httpStatus")]
        public int? HttpStatus { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// The time the content was fetched from the page, as an ISO 8601 timestamp. Absent when the engine returns a page without saying when it fetched it. The `parallel` engine reports only the start of the UTC day.<br/>
        /// Example: 2026-11-12T05:27:43.000Z
        /// </summary>
        /// <example>2026-11-12T05:27:43.000Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("retrieved_at")]
        public string? RetrievedAt { get; set; }

        /// <summary>
        /// Example: completed
        /// </summary>
        /// <example>completed</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ToolCallStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.ToolCallStatus Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("title")]
        public string? Title { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.OutputWebFetchServerToolItemTypeJsonConverter))]
        public global::OpenRouter.OutputWebFetchServerToolItemType Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        public string? Url { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OutputWebFetchServerToolItem" /> class.
        /// </summary>
        /// <param name="status">
        /// Example: completed
        /// </param>
        /// <param name="content"></param>
        /// <param name="error">
        /// The error message if the fetch failed.
        /// </param>
        /// <param name="httpStatus">
        /// The HTTP status code returned by the upstream URL fetch.
        /// </param>
        /// <param name="id"></param>
        /// <param name="retrievedAt">
        /// The time the content was fetched from the page, as an ISO 8601 timestamp. Absent when the engine returns a page without saying when it fetched it. The `parallel` engine reports only the start of the UTC day.<br/>
        /// Example: 2026-11-12T05:27:43.000Z
        /// </param>
        /// <param name="title"></param>
        /// <param name="type"></param>
        /// <param name="url"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OutputWebFetchServerToolItem(
            global::OpenRouter.ToolCallStatus status,
            string? content,
            string? error,
            int? httpStatus,
            string? id,
            string? retrievedAt,
            string? title,
            global::OpenRouter.OutputWebFetchServerToolItemType type,
            string? url)
        {
            this.Content = content;
            this.Error = error;
            this.HttpStatus = httpStatus;
            this.Id = id;
            this.RetrievedAt = retrievedAt;
            this.Status = status;
            this.Title = title;
            this.Type = type;
            this.Url = url;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OutputWebFetchServerToolItem" /> class.
        /// </summary>
        public OutputWebFetchServerToolItem()
        {
        }

    }
}