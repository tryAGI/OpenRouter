
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Per-model provider lists keyed by model permaslug. Empty object when unset. Each list holds at most 8 routes (counting every split member), and split shares must total 100.
    /// </summary>
    public sealed partial class ProviderRoutingConfigSummaryModels
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}