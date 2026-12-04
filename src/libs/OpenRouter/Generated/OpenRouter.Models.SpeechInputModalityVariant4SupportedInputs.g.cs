
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// `references` is how many `video_url` parts a request may send. A video may come with `input_audio` clips, never with an image, but only on an endpoint that accepts both itself: the model lists each modality from any endpoint, so check the endpoint's own `audio` modality for its clip limit; and the request bills at the endpoint's video rate.
    /// </summary>
    public sealed partial class SpeechInputModalityVariant4SupportedInputs
    {
        /// <summary>
        /// Example: {"max":1,"min":1,"type":"integer"}
        /// </summary>
        /// <example>{"max":1,"min":1,"type":"integer"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("references")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.SpeechReferenceCount References { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechInputModalityVariant4SupportedInputs" /> class.
        /// </summary>
        /// <param name="references">
        /// Example: {"max":1,"min":1,"type":"integer"}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SpeechInputModalityVariant4SupportedInputs(
            global::OpenRouter.SpeechReferenceCount references)
        {
            this.References = references ?? throw new global::System.ArgumentNullException(nameof(references));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechInputModalityVariant4SupportedInputs" /> class.
        /// </summary>
        public SpeechInputModalityVariant4SupportedInputs()
        {
        }

    }
}