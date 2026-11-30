
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ModelInputModalityV2Variant2SupportedInputsDetailLevels
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ModelInputModalityV2Variant2SupportedInputsDetailLevelsTypeJsonConverter))]
        public global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsDetailLevelsType Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("values")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsDetailLevelsValue> Values { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelInputModalityV2Variant2SupportedInputsDetailLevels" /> class.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ModelInputModalityV2Variant2SupportedInputsDetailLevels(
            global::System.Collections.Generic.IList<global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsDetailLevelsValue> values,
            global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsDetailLevelsType type)
        {
            this.Type = type;
            this.Values = values ?? throw new global::System.ArgumentNullException(nameof(values));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelInputModalityV2Variant2SupportedInputsDetailLevels" /> class.
        /// </summary>
        public ModelInputModalityV2Variant2SupportedInputsDetailLevels()
        {
        }

    }
}