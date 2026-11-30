
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ModelOutputModalityV2Variant1
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_length")]
        public global::OpenRouter.ModelOutputModalityV2Variant1MaxLength? MaxLength { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("passthrough_parameters")]
        public global::System.Collections.Generic.Dictionary<string, global::OpenRouter.ParameterDescriptor>? PassthroughParameters { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("streaming")]
        public bool? Streaming { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("supported_parameters")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, global::OpenRouter.ParameterDescriptor> SupportedParameters { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ModelOutputModalityV2Variant1TypeJsonConverter))]
        public global::OpenRouter.ModelOutputModalityV2Variant1Type Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelOutputModalityV2Variant1" /> class.
        /// </summary>
        /// <param name="supportedParameters"></param>
        /// <param name="maxLength"></param>
        /// <param name="passthroughParameters"></param>
        /// <param name="streaming"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ModelOutputModalityV2Variant1(
            global::System.Collections.Generic.Dictionary<string, global::OpenRouter.ParameterDescriptor> supportedParameters,
            global::OpenRouter.ModelOutputModalityV2Variant1MaxLength? maxLength,
            global::System.Collections.Generic.Dictionary<string, global::OpenRouter.ParameterDescriptor>? passthroughParameters,
            bool? streaming,
            global::OpenRouter.ModelOutputModalityV2Variant1Type type)
        {
            this.MaxLength = maxLength;
            this.PassthroughParameters = passthroughParameters;
            this.Streaming = streaming;
            this.SupportedParameters = supportedParameters ?? throw new global::System.ArgumentNullException(nameof(supportedParameters));
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelOutputModalityV2Variant1" /> class.
        /// </summary>
        public ModelOutputModalityV2Variant1()
        {
        }

    }
}