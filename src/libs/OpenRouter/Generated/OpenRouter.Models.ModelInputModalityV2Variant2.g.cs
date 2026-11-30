
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ModelInputModalityV2Variant2
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("passthrough_parameters")]
        public global::System.Collections.Generic.Dictionary<string, global::OpenRouter.ParameterDescriptor>? PassthroughParameters { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("supported_inputs")]
        public global::OpenRouter.ModelInputModalityV2Variant2SupportedInputs? SupportedInputs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ModelInputModalityV2Variant2TypeJsonConverter))]
        public global::OpenRouter.ModelInputModalityV2Variant2Type Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelInputModalityV2Variant2" /> class.
        /// </summary>
        /// <param name="passthroughParameters"></param>
        /// <param name="supportedInputs"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ModelInputModalityV2Variant2(
            global::System.Collections.Generic.Dictionary<string, global::OpenRouter.ParameterDescriptor>? passthroughParameters,
            global::OpenRouter.ModelInputModalityV2Variant2SupportedInputs? supportedInputs,
            global::OpenRouter.ModelInputModalityV2Variant2Type type)
        {
            this.PassthroughParameters = passthroughParameters;
            this.SupportedInputs = supportedInputs;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelInputModalityV2Variant2" /> class.
        /// </summary>
        public ModelInputModalityV2Variant2()
        {
        }

    }
}