
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ProviderRoutingConfigSummaryRequestOverridesFields
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider.allow_fallbacks")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ProviderRoutingConfigSummaryRequestOverridesFieldsProviderAllowFallbacksJsonConverter))]
        public global::OpenRouter.ProviderRoutingConfigSummaryRequestOverridesFieldsProviderAllowFallbacks? ProviderAllowFallbacks { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider.ignore")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ProviderRoutingConfigSummaryRequestOverridesFieldsProviderIgnoreJsonConverter))]
        public global::OpenRouter.ProviderRoutingConfigSummaryRequestOverridesFieldsProviderIgnore? ProviderIgnore { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider.only")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ProviderRoutingConfigSummaryRequestOverridesFieldsProviderOnlyJsonConverter))]
        public global::OpenRouter.ProviderRoutingConfigSummaryRequestOverridesFieldsProviderOnly? ProviderOnly { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider.order")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ProviderRoutingConfigSummaryRequestOverridesFieldsProviderOrderJsonConverter))]
        public global::OpenRouter.ProviderRoutingConfigSummaryRequestOverridesFieldsProviderOrder? ProviderOrder { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider.sort")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ProviderRoutingConfigSummaryRequestOverridesFieldsProviderSortJsonConverter))]
        public global::OpenRouter.ProviderRoutingConfigSummaryRequestOverridesFieldsProviderSort? ProviderSort { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ProviderRoutingConfigSummaryRequestOverridesFields" /> class.
        /// </summary>
        /// <param name="providerAllowFallbacks"></param>
        /// <param name="providerIgnore"></param>
        /// <param name="providerOnly"></param>
        /// <param name="providerOrder"></param>
        /// <param name="providerSort"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ProviderRoutingConfigSummaryRequestOverridesFields(
            global::OpenRouter.ProviderRoutingConfigSummaryRequestOverridesFieldsProviderAllowFallbacks? providerAllowFallbacks,
            global::OpenRouter.ProviderRoutingConfigSummaryRequestOverridesFieldsProviderIgnore? providerIgnore,
            global::OpenRouter.ProviderRoutingConfigSummaryRequestOverridesFieldsProviderOnly? providerOnly,
            global::OpenRouter.ProviderRoutingConfigSummaryRequestOverridesFieldsProviderOrder? providerOrder,
            global::OpenRouter.ProviderRoutingConfigSummaryRequestOverridesFieldsProviderSort? providerSort)
        {
            this.ProviderAllowFallbacks = providerAllowFallbacks;
            this.ProviderIgnore = providerIgnore;
            this.ProviderOnly = providerOnly;
            this.ProviderOrder = providerOrder;
            this.ProviderSort = providerSort;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProviderRoutingConfigSummaryRequestOverridesFields" /> class.
        /// </summary>
        public ProviderRoutingConfigSummaryRequestOverridesFields()
        {
        }

    }
}