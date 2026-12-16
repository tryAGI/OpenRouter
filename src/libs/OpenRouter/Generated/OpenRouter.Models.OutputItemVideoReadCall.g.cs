
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// The model asks your app for frames or audio from a video. Answer with a `video_read_call_output`, and replay this item unchanged.<br/>
    /// Example: {"call_id":"call_123","compression":0.05,"end_seconds":3,"execution":"client","frames":{"fps":2,"size":{"height":432,"width":768}},"id":"vrc_123","modalities":["frames","audio"],"start_seconds":1,"status":"completed","type":"video_read_call","video_id":"checkout"}
    /// </summary>
    public sealed partial class OutputItemVideoReadCall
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
        public double? EndSeconds { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("execution")]
        public string? Execution { get; set; }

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
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("modalities")]
        public global::System.Collections.Generic.IList<string>? Modalities { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_seconds")]
        public double? StartSeconds { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.OutputItemVideoReadCallStatusJsonConverter))]
        public global::OpenRouter.OutputItemVideoReadCallStatus? Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.OutputItemVideoReadCallTypeJsonConverter))]
        public global::OpenRouter.OutputItemVideoReadCallType Type { get; set; }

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
        /// Initializes a new instance of the <see cref="OutputItemVideoReadCall" /> class.
        /// </summary>
        /// <param name="callId"></param>
        /// <param name="id"></param>
        /// <param name="compression"></param>
        /// <param name="endSeconds"></param>
        /// <param name="execution"></param>
        /// <param name="frames">
        /// How to sample frames: crop in source pixels first, then resize to `size`.<br/>
        /// Example: {"fps":2,"size":{"height":432,"width":768}}
        /// </param>
        /// <param name="modalities"></param>
        /// <param name="startSeconds"></param>
        /// <param name="status"></param>
        /// <param name="type"></param>
        /// <param name="videoId"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OutputItemVideoReadCall(
            string callId,
            string id,
            double? compression,
            double? endSeconds,
            string? execution,
            global::OpenRouter.VideoReadFrames? frames,
            global::System.Collections.Generic.IList<string>? modalities,
            double? startSeconds,
            global::OpenRouter.OutputItemVideoReadCallStatus? status,
            global::OpenRouter.OutputItemVideoReadCallType type,
            string? videoId)
        {
            this.CallId = callId ?? throw new global::System.ArgumentNullException(nameof(callId));
            this.Compression = compression;
            this.EndSeconds = endSeconds;
            this.Execution = execution;
            this.Frames = frames;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Modalities = modalities;
            this.StartSeconds = startSeconds;
            this.Status = status;
            this.Type = type;
            this.VideoId = videoId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OutputItemVideoReadCall" /> class.
        /// </summary>
        public OutputItemVideoReadCall()
        {
        }

    }
}