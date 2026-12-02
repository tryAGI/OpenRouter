
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class EmbeddingsModelVariant2
    {
        /// <summary>
        /// Typed inputs the model accepts, following the Models API V2 document. The text input carries the context length.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_modalities")]
        public global::System.Collections.Generic.IList<global::OpenRouter.ModelInputModalityV2>? InputModalities { get; set; }

        /// <summary>
        /// Typed outputs with the request fields each accepts, following the Models API V2 document. Pricing stays in `pricing`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_modalities")]
        public global::System.Collections.Generic.IList<global::OpenRouter.ModelOutputModalityV2>? OutputModalities { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EmbeddingsModelVariant2" /> class.
        /// </summary>
        /// <param name="inputModalities">
        /// Typed inputs the model accepts, following the Models API V2 document. The text input carries the context length.
        /// </param>
        /// <param name="outputModalities">
        /// Typed outputs with the request fields each accepts, following the Models API V2 document. Pricing stays in `pricing`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EmbeddingsModelVariant2(
            global::System.Collections.Generic.IList<global::OpenRouter.ModelInputModalityV2>? inputModalities,
            global::System.Collections.Generic.IList<global::OpenRouter.ModelOutputModalityV2>? outputModalities)
        {
            this.InputModalities = inputModalities;
            this.OutputModalities = outputModalities;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EmbeddingsModelVariant2" /> class.
        /// </summary>
        public EmbeddingsModelVariant2()
        {
        }

    }
}