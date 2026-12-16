
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Video input content item<br/>
    /// Example: {"type":"input_video","video_url":"https://example.com/video.mp4"}
    /// </summary>
    public sealed partial class InputVideo
    {
        /// <summary>
        /// Offset where the clip ends, as seconds with an `s` suffix. Applied by providers that support video clipping (currently Google Gemini).<br/>
        /// Example: 40s
        /// </summary>
        /// <example>40s</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_offset")]
        public string? EndOffset { get; set; }

        /// <summary>
        /// Frames sampled per second, above 0 and at most 24. Applied by providers that support frame-rate control (currently Google Gemini).<br/>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("fps")]
        public double? Fps { get; set; }

        /// <summary>
        /// Video processing mode. `agentic` enables agentic video processing and `static` forces fixed-rate frame sampling on providers that support it (currently Google Gemini).<br/>
        /// Example: agentic
        /// </summary>
        /// <example>agentic</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("processing")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.InputVideoProcessingJsonConverter))]
        public global::OpenRouter.InputVideoProcessing? Processing { get; set; }

        /// <summary>
        /// Offset where the clip starts, as seconds with an `s` suffix. Applied by providers that support video clipping (currently Google Gemini).<br/>
        /// Example: 10s
        /// </summary>
        /// <example>10s</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_offset")]
        public string? StartOffset { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.InputVideoTypeJsonConverter))]
        public global::OpenRouter.InputVideoType Type { get; set; }

        /// <summary>
        /// A base64 data URL or remote URL that resolves to a video file
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("video_url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string VideoUrl { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="InputVideo" /> class.
        /// </summary>
        /// <param name="videoUrl">
        /// A base64 data URL or remote URL that resolves to a video file
        /// </param>
        /// <param name="endOffset">
        /// Offset where the clip ends, as seconds with an `s` suffix. Applied by providers that support video clipping (currently Google Gemini).<br/>
        /// Example: 40s
        /// </param>
        /// <param name="fps">
        /// Frames sampled per second, above 0 and at most 24. Applied by providers that support frame-rate control (currently Google Gemini).<br/>
        /// Example: 1
        /// </param>
        /// <param name="processing">
        /// Video processing mode. `agentic` enables agentic video processing and `static` forces fixed-rate frame sampling on providers that support it (currently Google Gemini).<br/>
        /// Example: agentic
        /// </param>
        /// <param name="startOffset">
        /// Offset where the clip starts, as seconds with an `s` suffix. Applied by providers that support video clipping (currently Google Gemini).<br/>
        /// Example: 10s
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public InputVideo(
            string videoUrl,
            string? endOffset,
            double? fps,
            global::OpenRouter.InputVideoProcessing? processing,
            string? startOffset,
            global::OpenRouter.InputVideoType type)
        {
            this.EndOffset = endOffset;
            this.Fps = fps;
            this.Processing = processing;
            this.StartOffset = startOffset;
            this.Type = type;
            this.VideoUrl = videoUrl ?? throw new global::System.ArgumentNullException(nameof(videoUrl));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InputVideo" /> class.
        /// </summary>
        public InputVideo()
        {
        }

    }
}