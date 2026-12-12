
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Audio input content item. Send either `input_audio` or `audio_url`.<br/>
    /// Example: {"input_audio":{"data":"SGVsbG8gV29ybGQ=","format":"mp3"},"type":"input_audio"}
    /// </summary>
    public sealed partial class InputAudio
    {
        /// <summary>
        /// Base64 audio as a `data:audio/wav` or `data:audio/mpeg` data URL
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio_url")]
        public string? AudioUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_audio")]
        public global::OpenRouter.InputAudioInputAudio1? InputAudio1 { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.InputAudioTypeJsonConverter))]
        public global::OpenRouter.InputAudioType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="InputAudio" /> class.
        /// </summary>
        /// <param name="audioUrl">
        /// Base64 audio as a `data:audio/wav` or `data:audio/mpeg` data URL
        /// </param>
        /// <param name="inputAudio1"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public InputAudio(
            string? audioUrl,
            global::OpenRouter.InputAudioInputAudio1? inputAudio1,
            global::OpenRouter.InputAudioType type)
        {
            this.AudioUrl = audioUrl;
            this.InputAudio1 = inputAudio1;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InputAudio" /> class.
        /// </summary>
        public InputAudio()
        {
        }

    }
}