
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Accepted width divided by height of each image, bounds included
    /// </summary>
    public sealed partial class ModelInputModalityV2Variant2SupportedInputsAspectRatio
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max")]
        public double? Max { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("min")]
        public double? Min { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ModelInputModalityV2Variant2SupportedInputsAspectRatioTypeJsonConverter))]
        public global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsAspectRatioType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelInputModalityV2Variant2SupportedInputsAspectRatio" /> class.
        /// </summary>
        /// <param name="max"></param>
        /// <param name="min"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ModelInputModalityV2Variant2SupportedInputsAspectRatio(
            double? max,
            double? min,
            global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsAspectRatioType type)
        {
            this.Max = max;
            this.Min = min;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelInputModalityV2Variant2SupportedInputsAspectRatio" /> class.
        /// </summary>
        public ModelInputModalityV2Variant2SupportedInputsAspectRatio()
        {
        }

    }
}