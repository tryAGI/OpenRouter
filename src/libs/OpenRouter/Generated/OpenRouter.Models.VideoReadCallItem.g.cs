
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// A replayed request from the model for frames or audio. Send every field back unchanged, including `compression`.<br/>
    /// Example: {"call_id":"call_123","compression":0.05,"end_seconds":3,"execution":"client","frames":{"fps":2,"size":{"height":432,"width":768}},"id":"vrc_123","modalities":["frames","audio"],"start_seconds":1,"status":"completed","type":"video_read_call","video_id":"checkout"}
    /// </summary>
    public sealed partial class VideoReadCallItem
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
        [global::System.Text.Json.Serialization.JsonPropertyName("compression")]
        public double? Compression { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_seconds")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double EndSeconds { get; set; }

        /// <summary>
        /// Where the video is read. Only `client` is supported: your app reads the frames and audio and returns them.<br/>
        /// Example: client
        /// </summary>
        /// <example>client</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("execution")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.VideoReadCallItemExecutionJsonConverter))]
        public global::OpenRouter.VideoReadCallItemExecution Execution { get; set; }

        /// <summary>
        /// How to sample frames: crop in source pixels first, then resize to `size`.<br/>
        /// Example: {"fps":2,"size":{"height":432,"width":768}}
        /// </summary>
        /// <example>{"fps":2,"size":{"height":432,"width":768}}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("frames")]
        public global::OpenRouter.VideoReadFrames? Frames { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("modalities")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::OpenRouter.VideoReadCallItemModalitie> Modalities { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_seconds")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double StartSeconds { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.VideoReadCallItemStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.VideoReadCallItemStatus Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.VideoReadCallItemTypeJsonConverter))]
        public global::OpenRouter.VideoReadCallItemType Type { get; set; }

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
        /// Initializes a new instance of the <see cref="VideoReadCallItem" /> class.
        /// </summary>
        /// <param name="callId"></param>
        /// <param name="endSeconds"></param>
        /// <param name="modalities"></param>
        /// <param name="startSeconds"></param>
        /// <param name="status"></param>
        /// <param name="compression"></param>
        /// <param name="execution">
        /// Where the video is read. Only `client` is supported: your app reads the frames and audio and returns them.<br/>
        /// Example: client
        /// </param>
        /// <param name="frames">
        /// How to sample frames: crop in source pixels first, then resize to `size`.<br/>
        /// Example: {"fps":2,"size":{"height":432,"width":768}}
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
        public VideoReadCallItem(
            string callId,
            double endSeconds,
            global::System.Collections.Generic.IList<global::OpenRouter.VideoReadCallItemModalitie> modalities,
            double startSeconds,
            global::OpenRouter.VideoReadCallItemStatus status,
            double? compression,
            global::OpenRouter.VideoReadCallItemExecution execution,
            global::OpenRouter.VideoReadFrames? frames,
            string? id,
            global::OpenRouter.VideoReadCallItemType type,
            string? videoId)
        {
            this.CallId = callId ?? throw new global::System.ArgumentNullException(nameof(callId));
            this.Compression = compression;
            this.EndSeconds = endSeconds;
            this.Execution = execution;
            this.Frames = frames;
            this.Id = id;
            this.Modalities = modalities ?? throw new global::System.ArgumentNullException(nameof(modalities));
            this.StartSeconds = startSeconds;
            this.Status = status;
            this.Type = type;
            this.VideoId = videoId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoReadCallItem" /> class.
        /// </summary>
        public VideoReadCallItem()
        {
        }

    }
}