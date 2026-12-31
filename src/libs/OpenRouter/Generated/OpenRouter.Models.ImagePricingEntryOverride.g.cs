
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ImagePricingEntryOverride
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cost_usd")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double CostUsd { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("min_unit_index")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double MinUnitIndex { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ImagePricingEntryOverride" /> class.
        /// </summary>
        /// <param name="costUsd"></param>
        /// <param name="minUnitIndex"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ImagePricingEntryOverride(
            double costUsd,
            double minUnitIndex)
        {
            this.CostUsd = costUsd;
            this.MinUnitIndex = minUnitIndex;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ImagePricingEntryOverride" /> class.
        /// </summary>
        public ImagePricingEntryOverride()
        {
        }

    }
}