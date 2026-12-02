
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// A speech-to-text model: its endpoints' members widened across endpoints, plus each endpoint with its own.
    /// </summary>
    public sealed partial class TranscriptionModel
    {
        /// <summary>
        /// Unix seconds when the model was added
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Created { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Description { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("endpoints")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::OpenRouter.TranscriptionModelEndpoint> Endpoints { get; set; }

        /// <summary>
        /// Example: openai/whisper-1
        /// </summary>
        /// <example>openai/whisper-1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Typed inputs the model accepts, following the Models API V2 document.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_modalities")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::OpenRouter.ModelInputModalityV2> InputModalities { get; set; }

        /// <summary>
        /// Example: OpenAI: Whisper
        /// </summary>
        /// <example>OpenAI: Whisper</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Typed outputs with the /api/v1/audio/transcriptions request fields each accepts, following the Models API V2 document.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_modalities")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::OpenRouter.ModelOutputModalityV2> OutputModalities { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TranscriptionModel" /> class.
        /// </summary>
        /// <param name="created">
        /// Unix seconds when the model was added
        /// </param>
        /// <param name="description"></param>
        /// <param name="endpoints"></param>
        /// <param name="id">
        /// Example: openai/whisper-1
        /// </param>
        /// <param name="inputModalities">
        /// Typed inputs the model accepts, following the Models API V2 document.
        /// </param>
        /// <param name="name">
        /// Example: OpenAI: Whisper
        /// </param>
        /// <param name="outputModalities">
        /// Typed outputs with the /api/v1/audio/transcriptions request fields each accepts, following the Models API V2 document.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TranscriptionModel(
            int created,
            string description,
            global::System.Collections.Generic.IList<global::OpenRouter.TranscriptionModelEndpoint> endpoints,
            string id,
            global::System.Collections.Generic.IList<global::OpenRouter.ModelInputModalityV2> inputModalities,
            string name,
            global::System.Collections.Generic.IList<global::OpenRouter.ModelOutputModalityV2> outputModalities)
        {
            this.Created = created;
            this.Description = description ?? throw new global::System.ArgumentNullException(nameof(description));
            this.Endpoints = endpoints ?? throw new global::System.ArgumentNullException(nameof(endpoints));
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.InputModalities = inputModalities ?? throw new global::System.ArgumentNullException(nameof(inputModalities));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.OutputModalities = outputModalities ?? throw new global::System.ArgumentNullException(nameof(outputModalities));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TranscriptionModel" /> class.
        /// </summary>
        public TranscriptionModel()
        {
        }

    }
}