
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// How to sample frames: crop in source pixels first, then resize to `size`.<br/>
    /// Example: {"fps":2,"size":{"height":432,"width":768}}
    /// </summary>
    public sealed partial class VideoReadFrames
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("crop")]
        public global::OpenRouter.VideoReadFramesCrop? Crop { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fps")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Fps { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("size")]
        public global::OpenRouter.VideoReadFramesSize? Size { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoReadFrames" /> class.
        /// </summary>
        /// <param name="fps"></param>
        /// <param name="crop"></param>
        /// <param name="size"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public VideoReadFrames(
            double fps,
            global::OpenRouter.VideoReadFramesCrop? crop,
            global::OpenRouter.VideoReadFramesSize? size)
        {
            this.Crop = crop;
            this.Fps = fps;
            this.Size = size;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoReadFrames" /> class.
        /// </summary>
        public VideoReadFrames()
        {
        }

    }
}