
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateProviderRoutingConfigRequestRequestOverridesFields
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider.allow_fallbacks")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.UpdateProviderRoutingConfigRequestRequestOverridesFieldsProviderAllowFallbacksJsonConverter))]
        public global::OpenRouter.UpdateProviderRoutingConfigRequestRequestOverridesFieldsProviderAllowFallbacks? ProviderAllowFallbacks { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider.ignore")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.UpdateProviderRoutingConfigRequestRequestOverridesFieldsProviderIgnoreJsonConverter))]
        public global::OpenRouter.UpdateProviderRoutingConfigRequestRequestOverridesFieldsProviderIgnore? ProviderIgnore { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider.only")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.UpdateProviderRoutingConfigRequestRequestOverridesFieldsProviderOnlyJsonConverter))]
        public global::OpenRouter.UpdateProviderRoutingConfigRequestRequestOverridesFieldsProviderOnly? ProviderOnly { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider.order")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.UpdateProviderRoutingConfigRequestRequestOverridesFieldsProviderOrderJsonConverter))]
        public global::OpenRouter.UpdateProviderRoutingConfigRequestRequestOverridesFieldsProviderOrder? ProviderOrder { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider.sort")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.UpdateProviderRoutingConfigRequestRequestOverridesFieldsProviderSortJsonConverter))]
        public global::OpenRouter.UpdateProviderRoutingConfigRequestRequestOverridesFieldsProviderSort? ProviderSort { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateProviderRoutingConfigRequestRequestOverridesFields" /> class.
        /// </summary>
        /// <param name="providerAllowFallbacks"></param>
        /// <param name="providerIgnore"></param>
        /// <param name="providerOnly"></param>
        /// <param name="providerOrder"></param>
        /// <param name="providerSort"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateProviderRoutingConfigRequestRequestOverridesFields(
            global::OpenRouter.UpdateProviderRoutingConfigRequestRequestOverridesFieldsProviderAllowFallbacks? providerAllowFallbacks,
            global::OpenRouter.UpdateProviderRoutingConfigRequestRequestOverridesFieldsProviderIgnore? providerIgnore,
            global::OpenRouter.UpdateProviderRoutingConfigRequestRequestOverridesFieldsProviderOnly? providerOnly,
            global::OpenRouter.UpdateProviderRoutingConfigRequestRequestOverridesFieldsProviderOrder? providerOrder,
            global::OpenRouter.UpdateProviderRoutingConfigRequestRequestOverridesFieldsProviderSort? providerSort)
        {
            this.ProviderAllowFallbacks = providerAllowFallbacks;
            this.ProviderIgnore = providerIgnore;
            this.ProviderOnly = providerOnly;
            this.ProviderOrder = providerOrder;
            this.ProviderSort = providerSort;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateProviderRoutingConfigRequestRequestOverridesFields" /> class.
        /// </summary>
        public UpdateProviderRoutingConfigRequestRequestOverridesFields()
        {
        }

    }
}