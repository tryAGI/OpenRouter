
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// A replayed request from the model for the metadata of a video.<br/>
    /// Example: {"call_id":"call_meta","execution":"client","id":"vmc_123","type":"video_metadata_call","video_id":"checkout"}
    /// </summary>
    public sealed partial class VideoMetadataCallItem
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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.VideoMetadataCallItemExecutionJsonConverter))]
        public global::OpenRouter.VideoMetadataCallItemExecution Execution { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.VideoMetadataCallItemTypeJsonConverter))]
        public global::OpenRouter.VideoMetadataCallItemType Type { get; set; }

        /// <summary>
        /// Your own identifier for the video. It is never resolved by OpenRouter or OpenAI.<br/>
        /// Example: checkout
        /// </summary>
        /// <example>checkout</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("video_id")]
        public string? VideoId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoMetadataCallItem" /> class.
        /// </summary>
        /// <param name="callId"></param>
        /// <param name="execution">
        /// Where the video is read. Only `client` is supported: your app reads the frames and audio and returns them.<br/>
        /// Example: client
        /// </param>
        /// <param name="id"></param>
        /// <param name="type"></param>
        /// <param name="videoId">
        /// Your own identifier for the video. It is never resolved by OpenRouter or OpenAI.<br/>
        /// Example: checkout
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public VideoMetadataCallItem(
            string callId,
            global::OpenRouter.VideoMetadataCallItemExecution execution,
            string? id,
            global::OpenRouter.VideoMetadataCallItemType type,
            string? videoId)
        {
            this.CallId = callId ?? throw new global::System.ArgumentNullException(nameof(callId));
            this.Execution = execution;
            this.Id = id;
            this.Type = type;
            this.VideoId = videoId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoMetadataCallItem" /> class.
        /// </summary>
        public VideoMetadataCallItem()
        {
        }

    }
}