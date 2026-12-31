
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Pricing SKUs with provider prefix stripped, values as strings. Read `pricing_sku_overrides` too: a SKU listed at 0 there has free leading units, not a free price.
    /// </summary>
    public sealed partial class VideoModelPricingSkus
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}