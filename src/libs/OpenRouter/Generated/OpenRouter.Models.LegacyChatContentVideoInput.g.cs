
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Video input object<br/>
    /// Example: {"url":"https://example.com/video.mp4"}
    /// </summary>
    public sealed partial class LegacyChatContentVideoInput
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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.LegacyChatContentVideoInputProcessingJsonConverter))]
        public global::OpenRouter.LegacyChatContentVideoInputProcessing? Processing { get; set; }

        /// <summary>
        /// Offset where the clip starts, as seconds with an `s` suffix. Applied by providers that support video clipping (currently Google Gemini).<br/>
        /// Example: 10s
        /// </summary>
        /// <example>10s</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_offset")]
        public string? StartOffset { get; set; }

        /// <summary>
        /// URL of the video (data: URLs supported)
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Url { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="LegacyChatContentVideoInput" /> class.
        /// </summary>
        /// <param name="url">
        /// URL of the video (data: URLs supported)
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
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public LegacyChatContentVideoInput(
            string url,
            string? endOffset,
            double? fps,
            global::OpenRouter.LegacyChatContentVideoInputProcessing? processing,
            string? startOffset)
        {
            this.EndOffset = endOffset;
            this.Fps = fps;
            this.Processing = processing;
            this.StartOffset = startOffset;
            this.Url = url ?? throw new global::System.ArgumentNullException(nameof(url));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LegacyChatContentVideoInput" /> class.
        /// </summary>
        public LegacyChatContentVideoInput()
        {
        }

    }
}