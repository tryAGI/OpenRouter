
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SpeechInputModalityVariant4
    {
        /// <summary>
        /// `references` is how many `video_url` parts a request may send. A video may come with `input_audio` clips, never with an image, but only on an endpoint that accepts both itself: the model lists each modality from any endpoint, so check the endpoint's own `audio` modality for its clip limit; and the request bills at the endpoint's video rate.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("supported_inputs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.SpeechInputModalityVariant4SupportedInputs SupportedInputs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.SpeechInputModalityVariant4TypeJsonConverter))]
        public global::OpenRouter.SpeechInputModalityVariant4Type Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechInputModalityVariant4" /> class.
        /// </summary>
        /// <param name="supportedInputs">
        /// `references` is how many `video_url` parts a request may send. A video may come with `input_audio` clips, never with an image, but only on an endpoint that accepts both itself: the model lists each modality from any endpoint, so check the endpoint's own `audio` modality for its clip limit; and the request bills at the endpoint's video rate.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SpeechInputModalityVariant4(
            global::OpenRouter.SpeechInputModalityVariant4SupportedInputs supportedInputs,
            global::OpenRouter.SpeechInputModalityVariant4Type type)
        {
            this.SupportedInputs = supportedInputs ?? throw new global::System.ArgumentNullException(nameof(supportedInputs));
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechInputModalityVariant4" /> class.
        /// </summary>
        public SpeechInputModalityVariant4()
        {
        }

    }
}