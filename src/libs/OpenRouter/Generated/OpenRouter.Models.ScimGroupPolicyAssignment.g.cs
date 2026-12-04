
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Guardrail policy attached to a SCIM group mapping for each policy type, or `null` when none. Members receive the group policy unless they have a manual assignment or opted out; when a member is in several mapped groups, the most restrictive policy of each type applies, and when policies cannot be ranked against each other (for example, a daily and a monthly budget), the policy from the newest mapping applies. `rate_limit` is `null` unless capacity policies are enabled for the account (Enterprise-only feature with a custom plan).<br/>
    /// Example: {"budget":"6f1c2d3e-4b5a-4c7d-8e9f-0a1b2c3d4e5f","model_availability":null,"moderation":null,"rate_limit":null,"scim_group_id":"2b3c4d5e-6f7a-4b8c-9d0e-1f2a3b4c5d6e","scim_group_mapping_id":"3c4d5e6f-7a8b-4c9d-8e0f-1a2b3c4d5e6f","workspace_id":"1a2b3c4d-5e6f-4a7b-8c9d-0e1f2a3b4c5d"}
    /// </summary>
    public sealed partial class ScimGroupPolicyAssignment
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("budget")]
        public global::System.Guid? Budget { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model_availability")]
        public global::System.Guid? ModelAvailability { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("moderation")]
        public global::System.Guid? Moderation { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rate_limit")]
        public global::System.Guid? RateLimit { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scim_group_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid ScimGroupId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scim_group_mapping_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid ScimGroupMappingId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid WorkspaceId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ScimGroupPolicyAssignment" /> class.
        /// </summary>
        /// <param name="scimGroupId"></param>
        /// <param name="scimGroupMappingId"></param>
        /// <param name="workspaceId"></param>
        /// <param name="budget"></param>
        /// <param name="modelAvailability"></param>
        /// <param name="moderation"></param>
        /// <param name="rateLimit"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ScimGroupPolicyAssignment(
            global::System.Guid scimGroupId,
            global::System.Guid scimGroupMappingId,
            global::System.Guid workspaceId,
            global::System.Guid? budget,
            global::System.Guid? modelAvailability,
            global::System.Guid? moderation,
            global::System.Guid? rateLimit)
        {
            this.Budget = budget;
            this.ModelAvailability = modelAvailability;
            this.Moderation = moderation;
            this.RateLimit = rateLimit;
            this.ScimGroupId = scimGroupId;
            this.ScimGroupMappingId = scimGroupMappingId;
            this.WorkspaceId = workspaceId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ScimGroupPolicyAssignment" /> class.
        /// </summary>
        public ScimGroupPolicyAssignment()
        {
        }

    }
}