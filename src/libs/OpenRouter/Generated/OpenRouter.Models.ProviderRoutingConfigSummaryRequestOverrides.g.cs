
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Rules for client routing overrides (such as provider.order or provider.only) that allow, ignore, or reject each field. Null when unset.
    /// </summary>
    public sealed partial class ProviderRoutingConfigSummaryRequestOverrides
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("default_action")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ProviderRoutingConfigSummaryRequestOverridesDefaultActionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.ProviderRoutingConfigSummaryRequestOverridesDefaultAction DefaultAction { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fields")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.ProviderRoutingConfigSummaryRequestOverridesFields Fields { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ProviderRoutingConfigSummaryRequestOverrides" /> class.
        /// </summary>
        /// <param name="defaultAction"></param>
        /// <param name="fields"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ProviderRoutingConfigSummaryRequestOverrides(
            global::OpenRouter.ProviderRoutingConfigSummaryRequestOverridesDefaultAction defaultAction,
            global::OpenRouter.ProviderRoutingConfigSummaryRequestOverridesFields fields)
        {
            this.DefaultAction = defaultAction;
            this.Fields = fields ?? throw new global::System.ArgumentNullException(nameof(fields));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProviderRoutingConfigSummaryRequestOverrides" /> class.
        /// </summary>
        public ProviderRoutingConfigSummaryRequestOverrides()
        {
        }

    }
}