
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// The model asks your app for the metadata of a video. Answer with a `video_metadata_call_output`.<br/>
    /// Example: {"call_id":"call_meta","execution":"client","id":"vmc_123","type":"video_metadata_call","video_id":"checkout"}
    /// </summary>
    public sealed partial class OutputItemVideoMetadataCall
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("call_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CallId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("execution")]
        public string? Execution { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.OutputItemVideoMetadataCallTypeJsonConverter))]
        public global::OpenRouter.OutputItemVideoMetadataCallType Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("video_id")]
        public string? VideoId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OutputItemVideoMetadataCall" /> class.
        /// </summary>
        /// <param name="callId"></param>
        /// <param name="id"></param>
        /// <param name="execution"></param>
        /// <param name="type"></param>
        /// <param name="videoId"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OutputItemVideoMetadataCall(
            string callId,
            string id,
            string? execution,
            global::OpenRouter.OutputItemVideoMetadataCallType type,
            string? videoId)
        {
            this.CallId = callId ?? throw new global::System.ArgumentNullException(nameof(callId));
            this.Execution = execution;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Type = type;
            this.VideoId = videoId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OutputItemVideoMetadataCall" /> class.
        /// </summary>
        public OutputItemVideoMetadataCall()
        {
        }

    }
}