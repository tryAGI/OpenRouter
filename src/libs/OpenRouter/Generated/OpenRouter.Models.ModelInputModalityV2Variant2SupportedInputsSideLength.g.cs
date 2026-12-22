
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Accepted width and height of each image; both sides must be in range
    /// </summary>
    public sealed partial class ModelInputModalityV2Variant2SupportedInputsSideLength
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max")]
        public int? Max { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("min")]
        public int? Min { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ModelInputModalityV2Variant2SupportedInputsSideLengthTypeJsonConverter))]
        public global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsSideLengthType Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unit")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ModelInputModalityV2Variant2SupportedInputsSideLengthUnitJsonConverter))]
        public global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsSideLengthUnit? Unit { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelInputModalityV2Variant2SupportedInputsSideLength" /> class.
        /// </summary>
        /// <param name="max"></param>
        /// <param name="min"></param>
        /// <param name="type"></param>
        /// <param name="unit"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ModelInputModalityV2Variant2SupportedInputsSideLength(
            int? max,
            int? min,
            global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsSideLengthType type,
            global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsSideLengthUnit? unit)
        {
            this.Max = max;
            this.Min = min;
            this.Type = type;
            this.Unit = unit;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelInputModalityV2Variant2SupportedInputsSideLength" /> class.
        /// </summary>
        public ModelInputModalityV2Variant2SupportedInputsSideLength()
        {
        }

    }
}