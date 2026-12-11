
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ProviderRoutingConfigSummaryModelVariant2SplitItem
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Provider { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("share")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Share { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ProviderRoutingConfigSummaryModelVariant2SplitItemTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.ProviderRoutingConfigSummaryModelVariant2SplitItemType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ProviderRoutingConfigSummaryModelVariant2SplitItem" /> class.
        /// </summary>
        /// <param name="provider"></param>
        /// <param name="share"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ProviderRoutingConfigSummaryModelVariant2SplitItem(
            string provider,
            int share,
            global::OpenRouter.ProviderRoutingConfigSummaryModelVariant2SplitItemType type)
        {
            this.Provider = provider ?? throw new global::System.ArgumentNullException(nameof(provider));
            this.Share = share;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProviderRoutingConfigSummaryModelVariant2SplitItem" /> class.
        /// </summary>
        public ProviderRoutingConfigSummaryModelVariant2SplitItem()
        {
        }

    }
}