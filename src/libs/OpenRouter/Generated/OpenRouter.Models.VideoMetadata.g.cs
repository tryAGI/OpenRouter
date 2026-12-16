
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Metadata your app read from the video.<br/>
    /// Example: {"duration_seconds":12,"has_audio":true,"height":1080,"source_fps":30,"width":1920}
    /// </summary>
    public sealed partial class VideoMetadata
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("duration_seconds")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double DurationSeconds { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("has_audio")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool HasAudio { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("height")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Height { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source_fps")]
        public double? SourceFps { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("width")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Width { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoMetadata" /> class.
        /// </summary>
        /// <param name="durationSeconds"></param>
        /// <param name="hasAudio"></param>
        /// <param name="height"></param>
        /// <param name="width"></param>
        /// <param name="sourceFps"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public VideoMetadata(
            double durationSeconds,
            bool hasAudio,
            double height,
            double width,
            double? sourceFps)
        {
            this.DurationSeconds = durationSeconds;
            this.HasAudio = hasAudio;
            this.Height = height;
            this.SourceFps = sourceFps;
            this.Width = width;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoMetadata" /> class.
        /// </summary>
        public VideoMetadata()
        {
        }

    }
}