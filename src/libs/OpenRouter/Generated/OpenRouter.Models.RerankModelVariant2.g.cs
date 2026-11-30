
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class RerankModelVariant2
    {
        /// <summary>
        /// Typed inputs the model accepts, following the Models API V2 document.<br/>
        /// Example: [{"supported_inputs":{"max_context_length":{"unit":"token","value":32000}},"type":"text"}, {"type":"image"}]
        /// </summary>
        /// <example>[{"supported_inputs":{"max_context_length":{"unit":"token","value":32000}},"type":"text"}, {"type":"image"}]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_modalities")]
        public global::System.Collections.Generic.IList<global::OpenRouter.ModelInputModalityV2>? InputModalities { get; set; }

        /// <summary>
        /// Typed outputs with the request fields each accepts, following the Models API V2 document.<br/>
        /// Example: [{"supported_parameters":{"top_n":{"min":1,"type":"integer"}},"type":"rerank"}]
        /// </summary>
        /// <example>[{"supported_parameters":{"top_n":{"min":1,"type":"integer"}},"type":"rerank"}]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_modalities")]
        public global::System.Collections.Generic.IList<global::OpenRouter.ModelOutputModalityV2>? OutputModalities { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RerankModelVariant2" /> class.
        /// </summary>
        /// <param name="inputModalities">
        /// Typed inputs the model accepts, following the Models API V2 document.<br/>
        /// Example: [{"supported_inputs":{"max_context_length":{"unit":"token","value":32000}},"type":"text"}, {"type":"image"}]
        /// </param>
        /// <param name="outputModalities">
        /// Typed outputs with the request fields each accepts, following the Models API V2 document.<br/>
        /// Example: [{"supported_parameters":{"top_n":{"min":1,"type":"integer"}},"type":"rerank"}]
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RerankModelVariant2(
            global::System.Collections.Generic.IList<global::OpenRouter.ModelInputModalityV2>? inputModalities,
            global::System.Collections.Generic.IList<global::OpenRouter.ModelOutputModalityV2>? outputModalities)
        {
            this.InputModalities = inputModalities;
            this.OutputModalities = outputModalities;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RerankModelVariant2" /> class.
        /// </summary>
        public RerankModelVariant2()
        {
        }

    }
}