
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// The targets the workspace rules may pin.
    /// </summary>
    public sealed partial class ListShadowRuleTargetsResponseData
    {
        /// <summary>
        /// BYOK credentials usable in the workspace whose allowed lists admit the workspace shadow key.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("byok_keys")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::OpenRouter.ShadowRuleByokKeyTarget> ByokKeys { get; set; }

        /// <summary>
        /// Private endpoints granted to your organization, public endpoints serving `model` when given, and public endpoints the workspace rules already pin.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("endpoints")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::OpenRouter.ShadowRuleEndpointTarget> Endpoints { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListShadowRuleTargetsResponseData" /> class.
        /// </summary>
        /// <param name="byokKeys">
        /// BYOK credentials usable in the workspace whose allowed lists admit the workspace shadow key.
        /// </param>
        /// <param name="endpoints">
        /// Private endpoints granted to your organization, public endpoints serving `model` when given, and public endpoints the workspace rules already pin.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListShadowRuleTargetsResponseData(
            global::System.Collections.Generic.IList<global::OpenRouter.ShadowRuleByokKeyTarget> byokKeys,
            global::System.Collections.Generic.IList<global::OpenRouter.ShadowRuleEndpointTarget> endpoints)
        {
            this.ByokKeys = byokKeys ?? throw new global::System.ArgumentNullException(nameof(byokKeys));
            this.Endpoints = endpoints ?? throw new global::System.ArgumentNullException(nameof(endpoints));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListShadowRuleTargetsResponseData" /> class.
        /// </summary>
        public ListShadowRuleTargetsResponseData()
        {
        }

    }
}