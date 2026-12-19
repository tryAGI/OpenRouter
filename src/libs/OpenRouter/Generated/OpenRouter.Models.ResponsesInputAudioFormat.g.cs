
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Raw PCM requires the source sample rate in Hz. Encoded containers carry their own sample rate.<br/>
    /// Example: {"sample_rate":16000,"type":"audio/pcm"}
    /// </summary>
    public sealed partial class ResponsesInputAudioFormat
    {
        /// <summary>
        /// Sample rate in Hz. Required only for raw PCM.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sample_rate")]
        public int? SampleRate { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ResponsesInputAudioFormatTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.ResponsesInputAudioFormatType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesInputAudioFormat" /> class.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="sampleRate">
        /// Sample rate in Hz. Required only for raw PCM.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResponsesInputAudioFormat(
            global::OpenRouter.ResponsesInputAudioFormatType type,
            int? sampleRate)
        {
            this.SampleRate = sampleRate;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesInputAudioFormat" /> class.
        /// </summary>
        public ResponsesInputAudioFormat()
        {
        }

    }
}