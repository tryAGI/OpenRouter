
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ModelOutputModalityV2Variant8
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_choice_options")]
        public int? MaxChoiceOptions { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_score_levels")]
        public int? MaxScoreLevels { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("passthrough_parameters")]
        public global::System.Collections.Generic.Dictionary<string, global::OpenRouter.ParameterDescriptor>? PassthroughParameters { get; set; }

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ModelOutputModalityV2Variant8TypeJsonConverter))]
        public global::OpenRouter.ModelOutputModalityV2Variant8Type Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelOutputModalityV2Variant8" /> class.
        /// </summary>
        /// <param name="supportedParameters"></param>
        /// <param name="maxChoiceOptions"></param>
        /// <param name="maxScoreLevels"></param>
        /// <param name="passthroughParameters"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ModelOutputModalityV2Variant8(
            global::System.Collections.Generic.Dictionary<string, global::OpenRouter.ParameterDescriptor> supportedParameters,
            int? maxChoiceOptions,
            int? maxScoreLevels,
            global::System.Collections.Generic.Dictionary<string, global::OpenRouter.ParameterDescriptor>? passthroughParameters,
            global::OpenRouter.ModelOutputModalityV2Variant8Type type)
        {
            this.MaxChoiceOptions = maxChoiceOptions;
            this.MaxScoreLevels = maxScoreLevels;
            this.PassthroughParameters = passthroughParameters;
            this.SupportedParameters = supportedParameters ?? throw new global::System.ArgumentNullException(nameof(supportedParameters));
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelOutputModalityV2Variant8" /> class.
        /// </summary>
        public ModelOutputModalityV2Variant8()
        {
        }

    }
}