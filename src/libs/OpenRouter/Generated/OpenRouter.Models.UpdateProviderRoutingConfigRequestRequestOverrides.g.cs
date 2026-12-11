
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Rules for client routing overrides. Replaces the entire request_overrides object when sent. Omit to keep the current value. Send null to clear.
    /// </summary>
    public sealed partial class UpdateProviderRoutingConfigRequestRequestOverrides
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("default_action")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.UpdateProviderRoutingConfigRequestRequestOverridesDefaultActionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.UpdateProviderRoutingConfigRequestRequestOverridesDefaultAction DefaultAction { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fields")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.UpdateProviderRoutingConfigRequestRequestOverridesFields Fields { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateProviderRoutingConfigRequestRequestOverrides" /> class.
        /// </summary>
        /// <param name="defaultAction"></param>
        /// <param name="fields"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateProviderRoutingConfigRequestRequestOverrides(
            global::OpenRouter.UpdateProviderRoutingConfigRequestRequestOverridesDefaultAction defaultAction,
            global::OpenRouter.UpdateProviderRoutingConfigRequestRequestOverridesFields fields)
        {
            this.DefaultAction = defaultAction;
            this.Fields = fields ?? throw new global::System.ArgumentNullException(nameof(fields));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateProviderRoutingConfigRequestRequestOverrides" /> class.
        /// </summary>
        public UpdateProviderRoutingConfigRequestRequestOverrides()
        {
        }

    }
}