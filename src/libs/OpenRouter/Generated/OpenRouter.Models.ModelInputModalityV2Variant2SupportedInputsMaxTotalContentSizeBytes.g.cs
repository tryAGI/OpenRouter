
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Largest accepted combined size of all decoded images in one request
    /// </summary>
    public sealed partial class ModelInputModalityV2Variant2SupportedInputsMaxTotalContentSizeBytes
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unit")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ModelInputModalityV2Variant2SupportedInputsMaxTotalContentSizeBytesUnitJsonConverter))]
        public global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsMaxTotalContentSizeBytesUnit? Unit { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Value { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelInputModalityV2Variant2SupportedInputsMaxTotalContentSizeBytes" /> class.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="unit"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ModelInputModalityV2Variant2SupportedInputsMaxTotalContentSizeBytes(
            int value,
            global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsMaxTotalContentSizeBytesUnit? unit)
        {
            this.Unit = unit;
            this.Value = value;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelInputModalityV2Variant2SupportedInputsMaxTotalContentSizeBytes" /> class.
        /// </summary>
        public ModelInputModalityV2Variant2SupportedInputsMaxTotalContentSizeBytes()
        {
        }

    }
}