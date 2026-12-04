
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Reference video the generated audio is made for (sound and voice matched to the footage, same length as the clip). At most one per request; it may come with one to three `input_audio` parts (voices for the footage, with `input` giving the words they speak) but never with an `image_url` part. Only routed to endpoints that support video references, which bill at their video rate.<br/>
    /// Example: {"type":"video_url","video_url":{"url":"https://example.com/clip.mp4"}}
    /// </summary>
    public sealed partial class SpeechInputReferenceVideo
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.SpeechInputReferenceVideoTypeJsonConverter))]
        public global::OpenRouter.SpeechInputReferenceVideoType Type { get; set; }

        /// <summary>
        /// Reference video input object<br/>
        /// Example: {"url":"https://example.com/clip.mp4"}
        /// </summary>
        /// <example>{"url":"https://example.com/clip.mp4"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("video_url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.SpeechInputReferenceVideoInput VideoUrl { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechInputReferenceVideo" /> class.
        /// </summary>
        /// <param name="videoUrl">
        /// Reference video input object<br/>
        /// Example: {"url":"https://example.com/clip.mp4"}
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SpeechInputReferenceVideo(
            global::OpenRouter.SpeechInputReferenceVideoInput videoUrl,
            global::OpenRouter.SpeechInputReferenceVideoType type)
        {
            this.Type = type;
            this.VideoUrl = videoUrl ?? throw new global::System.ArgumentNullException(nameof(videoUrl));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechInputReferenceVideo" /> class.
        /// </summary>
        public SpeechInputReferenceVideo()
        {
        }

    }
}