
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// An endpoint that serves a speech-to-text model, with its own members.
    /// </summary>
    public sealed partial class TranscriptionModelEndpoint
    {
        /// <summary>
        /// Typed inputs the model accepts, following the Models API V2 document.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_modalities")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::OpenRouter.ModelInputModalityV2> InputModalities { get; set; }

        /// <summary>
        /// Typed outputs with the /api/v1/audio/transcriptions request fields each accepts, following the Models API V2 document.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_modalities")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::OpenRouter.ModelOutputModalityV2> OutputModalities { get; set; }

        /// <summary>
        /// Example: OpenAI
        /// </summary>
        /// <example>OpenAI</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ProviderName { get; set; }

        /// <summary>
        /// Example: openai
        /// </summary>
        /// <example>openai</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider_slug")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ProviderSlug { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TranscriptionModelEndpoint" /> class.
        /// </summary>
        /// <param name="inputModalities">
        /// Typed inputs the model accepts, following the Models API V2 document.
        /// </param>
        /// <param name="outputModalities">
        /// Typed outputs with the /api/v1/audio/transcriptions request fields each accepts, following the Models API V2 document.
        /// </param>
        /// <param name="providerName">
        /// Example: OpenAI
        /// </param>
        /// <param name="providerSlug">
        /// Example: openai
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TranscriptionModelEndpoint(
            global::System.Collections.Generic.IList<global::OpenRouter.ModelInputModalityV2> inputModalities,
            global::System.Collections.Generic.IList<global::OpenRouter.ModelOutputModalityV2> outputModalities,
            string providerName,
            string providerSlug)
        {
            this.InputModalities = inputModalities ?? throw new global::System.ArgumentNullException(nameof(inputModalities));
            this.OutputModalities = outputModalities ?? throw new global::System.ArgumentNullException(nameof(outputModalities));
            this.ProviderName = providerName ?? throw new global::System.ArgumentNullException(nameof(providerName));
            this.ProviderSlug = providerSlug ?? throw new global::System.ArgumentNullException(nameof(providerSlug));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TranscriptionModelEndpoint" /> class.
        /// </summary>
        public TranscriptionModelEndpoint()
        {
        }

    }
}