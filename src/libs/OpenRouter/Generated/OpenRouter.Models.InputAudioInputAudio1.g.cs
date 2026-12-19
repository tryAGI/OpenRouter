
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Base64 audio with its container format or raw PCM sample rate.
    /// </summary>
    public sealed partial class InputAudioInputAudio1
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Data { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("format")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.InputAudioInputAudio1FormatJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.InputAudioInputAudio1Format Format { get; set; }

        /// <summary>
        /// Sample rate in Hz. Required only for raw PCM.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sample_rate")]
        public object? SampleRate { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="InputAudioInputAudio1" /> class.
        /// </summary>
        /// <param name="data"></param>
        /// <param name="format"></param>
        /// <param name="sampleRate">
        /// Sample rate in Hz. Required only for raw PCM.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public InputAudioInputAudio1(
            string data,
            global::OpenRouter.InputAudioInputAudio1Format format,
            object? sampleRate)
        {
            this.Data = data ?? throw new global::System.ArgumentNullException(nameof(data));
            this.Format = format;
            this.SampleRate = sampleRate;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InputAudioInputAudio1" /> class.
        /// </summary>
        public InputAudioInputAudio1()
        {
        }

    }
}