
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ShadowRuleEndpointTarget
    {
        /// <summary>
        /// The endpoint ID, for `target_endpoint_id`.<br/>
        /// Example: 7f1e2d3c-4b5a-4c6d-8e7f-901234567890
        /// </summary>
        /// <example>7f1e2d3c-4b5a-4c6d-8e7f-901234567890</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid Id { get; set; }

        /// <summary>
        /// Why the workspace's data policy (account privacy settings and the guardrails its shadow key runs under) refuses copies on this endpoint. Empty when it accepts them; a rule can pin the endpoint only then. `null` when the workspace has no live shadow key to check against.<br/>
        /// Example: []
        /// </summary>
        /// <example>[]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("ineligibility_reasons")]
        public global::System.Collections.Generic.IList<global::OpenRouter.ShadowRuleEndpointTargetIneligibilityReason>? IneligibilityReasons { get; set; }

        /// <summary>
        /// Whether the endpoint is not yet active, so it receives shadow copies only.<br/>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_draft")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsDraft { get; set; }

        /// <summary>
        /// Whether this is a private endpoint granted to your organization.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_private")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsPrivate { get; set; }

        /// <summary>
        /// The model variant the endpoint serves. A rule pinning the endpoint must copy this model: its `target_model`, or its `source_model` when `target_model` is `null`.<br/>
        /// Example: anthropic/claude-opus-5.5-20260921
        /// </summary>
        /// <example>anthropic/claude-opus-5.5-20260921</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Model { get; set; }

        /// <summary>
        /// The provider as the catalog names it.<br/>
        /// Example: Anthropic
        /// </summary>
        /// <example>Anthropic</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ProviderName { get; set; }

        /// <summary>
        /// The region the endpoint is pinned to, `null` when it pins none.<br/>
        /// Example: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        /// <example>openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider_region")]
        public string? ProviderRegion { get; set; }

        /// <summary>
        /// The endpoint quantization, `null` when unknown.<br/>
        /// Example: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        /// <example>openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("quantization")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ShadowRuleEndpointTargetQuantizationJsonConverter))]
        public global::OpenRouter.ShadowRuleEndpointTargetQuantization? Quantization { get; set; }

        /// <summary>
        /// The service tier the endpoint sells under, `null` for the default tier.<br/>
        /// Example: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        /// <example>openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("service_tier")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ShadowRuleEndpointTargetServiceTierJsonConverter))]
        public global::OpenRouter.ShadowRuleEndpointTargetServiceTier? ServiceTier { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ShadowRuleEndpointTarget" /> class.
        /// </summary>
        /// <param name="id">
        /// The endpoint ID, for `target_endpoint_id`.<br/>
        /// Example: 7f1e2d3c-4b5a-4c6d-8e7f-901234567890
        /// </param>
        /// <param name="isDraft">
        /// Whether the endpoint is not yet active, so it receives shadow copies only.<br/>
        /// Example: false
        /// </param>
        /// <param name="isPrivate">
        /// Whether this is a private endpoint granted to your organization.<br/>
        /// Example: true
        /// </param>
        /// <param name="model">
        /// The model variant the endpoint serves. A rule pinning the endpoint must copy this model: its `target_model`, or its `source_model` when `target_model` is `null`.<br/>
        /// Example: anthropic/claude-opus-5.5-20260921
        /// </param>
        /// <param name="providerName">
        /// The provider as the catalog names it.<br/>
        /// Example: Anthropic
        /// </param>
        /// <param name="ineligibilityReasons">
        /// Why the workspace's data policy (account privacy settings and the guardrails its shadow key runs under) refuses copies on this endpoint. Empty when it accepts them; a rule can pin the endpoint only then. `null` when the workspace has no live shadow key to check against.<br/>
        /// Example: []
        /// </param>
        /// <param name="providerRegion">
        /// The region the endpoint is pinned to, `null` when it pins none.<br/>
        /// Example: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="quantization">
        /// The endpoint quantization, `null` when unknown.<br/>
        /// Example: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="serviceTier">
        /// The service tier the endpoint sells under, `null` for the default tier.<br/>
        /// Example: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ShadowRuleEndpointTarget(
            global::System.Guid id,
            bool isDraft,
            bool isPrivate,
            string model,
            string providerName,
            global::System.Collections.Generic.IList<global::OpenRouter.ShadowRuleEndpointTargetIneligibilityReason>? ineligibilityReasons,
            string? providerRegion,
            global::OpenRouter.ShadowRuleEndpointTargetQuantization? quantization,
            global::OpenRouter.ShadowRuleEndpointTargetServiceTier? serviceTier)
        {
            this.Id = id;
            this.IneligibilityReasons = ineligibilityReasons;
            this.IsDraft = isDraft;
            this.IsPrivate = isPrivate;
            this.Model = model ?? throw new global::System.ArgumentNullException(nameof(model));
            this.ProviderName = providerName ?? throw new global::System.ArgumentNullException(nameof(providerName));
            this.ProviderRegion = providerRegion;
            this.Quantization = quantization;
            this.ServiceTier = serviceTier;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ShadowRuleEndpointTarget" /> class.
        /// </summary>
        public ShadowRuleEndpointTarget()
        {
        }

    }
}