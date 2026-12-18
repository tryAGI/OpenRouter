
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Example: {"data":{"byok_keys":[{"allowed_models":null,"id":"3f2b9c1e-5d6a-4e7b-9c8d-0a1b2c3d4e5f","name":"Production Anthropic Key"}],"endpoints":[{"id":"7f1e2d3c-4b5a-4c6d-8e7f-901234567890","ineligibility_reasons":[],"is_draft":false,"is_private":true,"model":"anthropic/claude-opus-5.5-20260921","provider_name":"Anthropic","provider_region":null,"quantization":null,"service_tier":null}]}}
    /// </summary>
    public sealed partial class ListShadowRuleTargetsResponse
    {
        /// <summary>
        /// The targets the workspace rules may pin.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.ListShadowRuleTargetsResponseData Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListShadowRuleTargetsResponse" /> class.
        /// </summary>
        /// <param name="data">
        /// The targets the workspace rules may pin.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListShadowRuleTargetsResponse(
            global::OpenRouter.ListShadowRuleTargetsResponseData data)
        {
            this.Data = data ?? throw new global::System.ArgumentNullException(nameof(data));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListShadowRuleTargetsResponse" /> class.
        /// </summary>
        public ListShadowRuleTargetsResponse()
        {
        }

    }
}