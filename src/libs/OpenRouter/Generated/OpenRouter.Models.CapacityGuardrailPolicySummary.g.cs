
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CapacityGuardrailPolicySummary
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("api_key_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int ApiKeyCount { get; set; }

        /// <summary>
        /// Example: {"bucket_by":["member","model"],"limits":[{"limit":100000,"models":"all","unit":"tokens"}]}
        /// </summary>
        /// <example>{"bucket_by":["member","model"],"limits":[{"limit":100000,"models":"all","unit":"tokens"}]}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("config")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.GuardrailCapacityPolicyConfig Config { get; set; }

        /// <summary>
        /// Policy ID<br/>
        /// Example: 550e8400-e29b-41d4-a716-446655440000
        /// </summary>
        /// <example>550e8400-e29b-41d4-a716-446655440000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_workspace_default")]
        public bool? IsWorkspaceDefault { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("member_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int MemberCount { get; set; }

        /// <summary>
        /// Policy name<br/>
        /// Example: Engineering monthly budget
        /// </summary>
        /// <example>Engineering monthly budget</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("policy_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.CapacityGuardrailPolicySummaryPolicyTypeJsonConverter))]
        public global::OpenRouter.CapacityGuardrailPolicySummaryPolicyType PolicyType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        public string? UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CapacityGuardrailPolicySummary" /> class.
        /// </summary>
        /// <param name="apiKeyCount"></param>
        /// <param name="config">
        /// Example: {"bucket_by":["member","model"],"limits":[{"limit":100000,"models":"all","unit":"tokens"}]}
        /// </param>
        /// <param name="id">
        /// Policy ID<br/>
        /// Example: 550e8400-e29b-41d4-a716-446655440000
        /// </param>
        /// <param name="memberCount"></param>
        /// <param name="name">
        /// Policy name<br/>
        /// Example: Engineering monthly budget
        /// </param>
        /// <param name="isWorkspaceDefault"></param>
        /// <param name="policyType"></param>
        /// <param name="updatedAt"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CapacityGuardrailPolicySummary(
            int apiKeyCount,
            global::OpenRouter.GuardrailCapacityPolicyConfig config,
            global::System.Guid id,
            int memberCount,
            string name,
            bool? isWorkspaceDefault,
            global::OpenRouter.CapacityGuardrailPolicySummaryPolicyType policyType,
            string? updatedAt)
        {
            this.ApiKeyCount = apiKeyCount;
            this.Config = config ?? throw new global::System.ArgumentNullException(nameof(config));
            this.Id = id;
            this.IsWorkspaceDefault = isWorkspaceDefault;
            this.MemberCount = memberCount;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.PolicyType = policyType;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CapacityGuardrailPolicySummary" /> class.
        /// </summary>
        public CapacityGuardrailPolicySummary()
        {
        }

    }
}