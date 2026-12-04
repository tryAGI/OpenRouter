
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Example: {"supported_parameters":{"voice":{"type":"enum","values":["alloy","coral"]}},"type":"speech"}
    /// </summary>
    public sealed partial class SpeechOutputModality
    {
        /// <summary>
        /// BCP 47 tags of the languages the provider documents for this output, for example `en`, `hi` or `pt-BR`. How the language is chosen (from the text, the voice, or a provider option) varies by provider. Absent: not described.<br/>
        /// Example: [en, fr, hi]
        /// </summary>
        /// <example>[en, fr, hi]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("languages")]
        public global::System.Collections.Generic.IList<string>? Languages { get; set; }

        /// <summary>
        /// Example: {"instructions":{"type":"unknown"},"response_format":{"type":"enum","values":["mp3","pcm"]},"speed":{"max":4,"min":0.25,"type":"range"},"stream_format":{"type":"enum","values":["audio","sse"]},"timestamp_granularities":{"type":"enum","values":["word","character"]},"voice":{"type":"enum","values":["alloy","coral"]}}
        /// </summary>
        /// <example>{"instructions":{"type":"unknown"},"response_format":{"type":"enum","values":["mp3","pcm"]},"speed":{"max":4,"min":0.25,"type":"range"},"stream_format":{"type":"enum","values":["audio","sse"]},"timestamp_granularities":{"type":"enum","values":["word","character"]},"voice":{"type":"enum","values":["alloy","coral"]}}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("supported_parameters")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.SpeechSupportedParameters SupportedParameters { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.SpeechOutputModalityTypeJsonConverter))]
        public global::OpenRouter.SpeechOutputModalityType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechOutputModality" /> class.
        /// </summary>
        /// <param name="supportedParameters">
        /// Example: {"instructions":{"type":"unknown"},"response_format":{"type":"enum","values":["mp3","pcm"]},"speed":{"max":4,"min":0.25,"type":"range"},"stream_format":{"type":"enum","values":["audio","sse"]},"timestamp_granularities":{"type":"enum","values":["word","character"]},"voice":{"type":"enum","values":["alloy","coral"]}}
        /// </param>
        /// <param name="languages">
        /// BCP 47 tags of the languages the provider documents for this output, for example `en`, `hi` or `pt-BR`. How the language is chosen (from the text, the voice, or a provider option) varies by provider. Absent: not described.<br/>
        /// Example: [en, fr, hi]
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SpeechOutputModality(
            global::OpenRouter.SpeechSupportedParameters supportedParameters,
            global::System.Collections.Generic.IList<string>? languages,
            global::OpenRouter.SpeechOutputModalityType type)
        {
            this.Languages = languages;
            this.SupportedParameters = supportedParameters ?? throw new global::System.ArgumentNullException(nameof(supportedParameters));
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechOutputModality" /> class.
        /// </summary>
        public SpeechOutputModality()
        {
        }

    }
}