
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Example: {"enabled":false,"sample_percent":25}
    /// </summary>
    public sealed partial class UpdateShadowRuleRequest
    {
        /// <summary>
        /// Whether the rule copies traffic. A paused rule keeps its settings. Omit to keep the stored value.<br/>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        /// <summary>
        /// The sampling percentage for matching traffic. Requests are bucketed by resolved session ID, then by conversation ID when available, otherwise sampled individually. `null` and `100` copy every matching request. Omit to keep the stored value; `null` copies every matching request.<br/>
        /// Example: 10
        /// </summary>
        /// <example>10</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("sample_percent")]
        public int? SamplePercent { get; set; }

        /// <summary>
        /// The model whose requests are copied: a request matches when the first model the router resolves for it is this one. A model variant permaslug: the `canonical_slug` of a model in `GET /api/v1/models`, followed by the variant suffix of its `id` for a variant such as `:free`. Stored and returned exactly as sent; slugs and aliases are rejected, not resolved. Fixed at creation. Accepted only when equal to the stored value.<br/>
        /// Example: anthropic/claude-opus-5.5-20260921
        /// </summary>
        /// <example>anthropic/claude-opus-5.5-20260921</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("source_model")]
        public string? SourceModel { get; set; }

        /// <summary>
        /// The BYOK credential (`id` from `/api/v1/byok`) every copy is pinned to, with no fallback. Exactly one of this and `target_endpoint_id` is set. Omit to keep the stored value. Switching to an endpoint sends this as `null` with `target_endpoint_id`.<br/>
        /// Example: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        /// <example>openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("target_byok_key_id")]
        public global::System.Guid? TargetByokKeyId { get; set; }

        /// <summary>
        /// The endpoint every copy is pinned to, with no fallback: a private endpoint granted to your organization or a public endpoint, as listed by `GET /api/v1/routing/shadow-rules/targets`. Exactly one of this and `target_byok_key_id` is set. Omit to keep the stored value. Switching to a BYOK credential sends this as `null` with `target_byok_key_id`.<br/>
        /// Example: 7f1e2d3c-4b5a-4c6d-8e7f-901234567890
        /// </summary>
        /// <example>7f1e2d3c-4b5a-4c6d-8e7f-901234567890</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("target_endpoint_id")]
        public global::System.Guid? TargetEndpointId { get; set; }

        /// <summary>
        /// The model each copy runs. `null` runs the copy on `source_model`. A model variant permaslug: the `canonical_slug` of a model in `GET /api/v1/models`, followed by the variant suffix of its `id` for a variant such as `:free`. Stored and returned exactly as sent; slugs and aliases are rejected, not resolved. Omit to keep the stored value; `null` clears it.<br/>
        /// Example: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        /// <example>openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("target_model")]
        public string? TargetModel { get; set; }

        /// <summary>
        /// The workspace whose traffic the rule copies. Fixed at creation: a rule cannot move between workspaces. Accepted only when equal to the stored value.<br/>
        /// Example: 550e8400-e29b-41d4-a716-446655440000
        /// </summary>
        /// <example>550e8400-e29b-41d4-a716-446655440000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace_id")]
        public global::System.Guid? WorkspaceId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateShadowRuleRequest" /> class.
        /// </summary>
        /// <param name="enabled">
        /// Whether the rule copies traffic. A paused rule keeps its settings. Omit to keep the stored value.<br/>
        /// Example: false
        /// </param>
        /// <param name="samplePercent">
        /// The sampling percentage for matching traffic. Requests are bucketed by resolved session ID, then by conversation ID when available, otherwise sampled individually. `null` and `100` copy every matching request. Omit to keep the stored value; `null` copies every matching request.<br/>
        /// Example: 10
        /// </param>
        /// <param name="sourceModel">
        /// The model whose requests are copied: a request matches when the first model the router resolves for it is this one. A model variant permaslug: the `canonical_slug` of a model in `GET /api/v1/models`, followed by the variant suffix of its `id` for a variant such as `:free`. Stored and returned exactly as sent; slugs and aliases are rejected, not resolved. Fixed at creation. Accepted only when equal to the stored value.<br/>
        /// Example: anthropic/claude-opus-5.5-20260921
        /// </param>
        /// <param name="targetByokKeyId">
        /// The BYOK credential (`id` from `/api/v1/byok`) every copy is pinned to, with no fallback. Exactly one of this and `target_endpoint_id` is set. Omit to keep the stored value. Switching to an endpoint sends this as `null` with `target_endpoint_id`.<br/>
        /// Example: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="targetEndpointId">
        /// The endpoint every copy is pinned to, with no fallback: a private endpoint granted to your organization or a public endpoint, as listed by `GET /api/v1/routing/shadow-rules/targets`. Exactly one of this and `target_byok_key_id` is set. Omit to keep the stored value. Switching to a BYOK credential sends this as `null` with `target_byok_key_id`.<br/>
        /// Example: 7f1e2d3c-4b5a-4c6d-8e7f-901234567890
        /// </param>
        /// <param name="targetModel">
        /// The model each copy runs. `null` runs the copy on `source_model`. A model variant permaslug: the `canonical_slug` of a model in `GET /api/v1/models`, followed by the variant suffix of its `id` for a variant such as `:free`. Stored and returned exactly as sent; slugs and aliases are rejected, not resolved. Omit to keep the stored value; `null` clears it.<br/>
        /// Example: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="workspaceId">
        /// The workspace whose traffic the rule copies. Fixed at creation: a rule cannot move between workspaces. Accepted only when equal to the stored value.<br/>
        /// Example: 550e8400-e29b-41d4-a716-446655440000
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateShadowRuleRequest(
            bool? enabled,
            int? samplePercent,
            string? sourceModel,
            global::System.Guid? targetByokKeyId,
            global::System.Guid? targetEndpointId,
            string? targetModel,
            global::System.Guid? workspaceId)
        {
            this.Enabled = enabled;
            this.SamplePercent = samplePercent;
            this.SourceModel = sourceModel;
            this.TargetByokKeyId = targetByokKeyId;
            this.TargetEndpointId = targetEndpointId;
            this.TargetModel = targetModel;
            this.WorkspaceId = workspaceId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateShadowRuleRequest" /> class.
        /// </summary>
        public UpdateShadowRuleRequest()
        {
        }

    }
}