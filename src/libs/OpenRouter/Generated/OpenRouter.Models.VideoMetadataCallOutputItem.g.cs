
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Your answer to a `video_metadata_call`, matched by `call_id`.<br/>
    /// Example: {"call_id":"call_meta","execution":"client","output":{"duration_seconds":12,"has_audio":true,"height":1080,"source_fps":30,"width":1920},"type":"video_metadata_call_output"}
    /// </summary>
    public sealed partial class VideoMetadataCallOutputItem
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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.VideoMetadataCallOutputItemExecutionJsonConverter))]
        public global::OpenRouter.VideoMetadataCallOutputItemExecution Execution { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.AnyOfJsonConverter<global::OpenRouter.VideoMetadata, string>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.AnyOf<global::OpenRouter.VideoMetadata, string> Output { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.VideoMetadataCallOutputItemTypeJsonConverter))]
        public global::OpenRouter.VideoMetadataCallOutputItemType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoMetadataCallOutputItem" /> class.
        /// </summary>
        /// <param name="callId"></param>
        /// <param name="output"></param>
        /// <param name="execution">
        /// Where the video is read. Only `client` is supported: your app reads the frames and audio and returns them.<br/>
        /// Example: client
        /// </param>
        /// <param name="id"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public VideoMetadataCallOutputItem(
            string callId,
            global::OpenRouter.AnyOf<global::OpenRouter.VideoMetadata, string> output,
            global::OpenRouter.VideoMetadataCallOutputItemExecution execution,
            string? id,
            global::OpenRouter.VideoMetadataCallOutputItemType type)
        {
            this.CallId = callId ?? throw new global::System.ArgumentNullException(nameof(callId));
            this.Execution = execution;
            this.Id = id;
            this.Output = output;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoMetadataCallOutputItem" /> class.
        /// </summary>
        public VideoMetadataCallOutputItem()
        {
        }

    }
}