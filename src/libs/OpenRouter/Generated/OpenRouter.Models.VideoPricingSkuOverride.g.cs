
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Prices that apply from a unit position on.<br/>
    /// Example: {"min_unit_index":5,"reference_images":"0.04"}
    /// </summary>
    public sealed partial class VideoPricingSkuOverride
    {
        /// <summary>
        /// Condition: the prices in this entry apply to the units from this position on, counted from 0 within the request. Earlier units keep the price in `pricing_skus`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("min_unit_index")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int MinUnitIndex { get; set; }

        /// <summary>
        /// Overridden price in USD per reference image
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reference_images")]
        public string? ReferenceImages { get; set; }

        /// <summary>
        /// Overridden price in USD per reference input image
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reference_input_images")]
        public string? ReferenceInputImages { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoPricingSkuOverride" /> class.
        /// </summary>
        /// <param name="minUnitIndex">
        /// Condition: the prices in this entry apply to the units from this position on, counted from 0 within the request. Earlier units keep the price in `pricing_skus`.
        /// </param>
        /// <param name="referenceImages">
        /// Overridden price in USD per reference image
        /// </param>
        /// <param name="referenceInputImages">
        /// Overridden price in USD per reference input image
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public VideoPricingSkuOverride(
            int minUnitIndex,
            string? referenceImages,
            string? referenceInputImages)
        {
            this.MinUnitIndex = minUnitIndex;
            this.ReferenceImages = referenceImages;
            this.ReferenceInputImages = referenceInputImages;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoPricingSkuOverride" /> class.
        /// </summary>
        public VideoPricingSkuOverride()
        {
        }

    }
}