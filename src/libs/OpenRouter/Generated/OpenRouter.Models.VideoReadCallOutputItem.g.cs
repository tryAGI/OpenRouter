
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Your answer to a `video_read_call`, matched by `call_id`.<br/>
    /// Example: {"call_id":"call_123","execution":"client","output":{"frames":[{"image_url":"data:image/jpeg;base64,/9j/4AAQ","timestamp_seconds":1}]},"status":"completed","type":"video_read_call_output"}
    /// </summary>
    public sealed partial class VideoReadCallOutputItem
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("call_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CallId { get; set; }

        /// <summary>
        /// Where the video is read. Only `client` is supported: your app reads the frames and audio and returns them.<br/>
        /// Example: client
        /// </summary>
        /// <example>client</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("execution")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.VideoReadCallOutputItemExecutionJsonConverter))]
        public global::OpenRouter.VideoReadCallOutputItemExecution Execution { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.AnyOfJsonConverter<global::OpenRouter.VideoReadResult, string>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.AnyOf<global::OpenRouter.VideoReadResult, string> Output { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.VideoReadCallOutputItemStatusJsonConverter))]
        public global::OpenRouter.VideoReadCallOutputItemStatus Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.VideoReadCallOutputItemTypeJsonConverter))]
        public global::OpenRouter.VideoReadCallOutputItemType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoReadCallOutputItem" /> class.
        /// </summary>
        /// <param name="callId"></param>
        /// <param name="output"></param>
        /// <param name="execution">
        /// Where the video is read. Only `client` is supported: your app reads the frames and audio and returns them.<br/>
        /// Example: client
        /// </param>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public VideoReadCallOutputItem(
            string callId,
            global::OpenRouter.AnyOf<global::OpenRouter.VideoReadResult, string> output,
            global::OpenRouter.VideoReadCallOutputItemExecution execution,
            string? id,
            global::OpenRouter.VideoReadCallOutputItemStatus status,
            global::OpenRouter.VideoReadCallOutputItemType type)
        {
            this.CallId = callId ?? throw new global::System.ArgumentNullException(nameof(callId));
            this.Execution = execution;
            this.Id = id;
            this.Output = output;
            this.Status = status;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoReadCallOutputItem" /> class.
        /// </summary>
        public VideoReadCallOutputItem()
        {
        }

    }
}