
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Example: {"created_at":"2025-08-24T10:30:00.000Z","id":"scimgrm_2abc123","precedence":1,"role":"member","scim_group_display_name":"Engineering","scim_group_id":"550e8400-e29b-41d4-a716-446655440000","updated_at":"2025-08-24T10:30:00.000Z"}
    /// </summary>
    public sealed partial class ScimOrganizationRoleMapping
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Resolution order when a user is in several mapped groups; lower wins.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("precedence")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Precedence { get; set; }

        /// <summary>
        /// Organization role granted to members of the mapped SCIM group. `viewer` grants read-only organization access and is available only to organizations with viewer roles enabled; other organizations receive a 400 error.<br/>
        /// Example: member
        /// </summary>
        /// <example>member</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ScimOrganizationRoleMappingRoleJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.ScimOrganizationRoleMappingRole Role { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scim_group_display_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ScimGroupDisplayName { get; set; }

        /// <summary>
        /// ID of the SCIM group (from `GET /scim/groups`). `null` when the identity provider group has not been synced yet.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scim_group_id")]
        public global::System.Guid? ScimGroupId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ScimOrganizationRoleMapping" /> class.
        /// </summary>
        /// <param name="createdAt"></param>
        /// <param name="id"></param>
        /// <param name="precedence">
        /// Resolution order when a user is in several mapped groups; lower wins.
        /// </param>
        /// <param name="role">
        /// Organization role granted to members of the mapped SCIM group. `viewer` grants read-only organization access and is available only to organizations with viewer roles enabled; other organizations receive a 400 error.<br/>
        /// Example: member
        /// </param>
        /// <param name="scimGroupDisplayName"></param>
        /// <param name="updatedAt"></param>
        /// <param name="scimGroupId">
        /// ID of the SCIM group (from `GET /scim/groups`). `null` when the identity provider group has not been synced yet.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ScimOrganizationRoleMapping(
            string createdAt,
            string id,
            int precedence,
            global::OpenRouter.ScimOrganizationRoleMappingRole role,
            string scimGroupDisplayName,
            string updatedAt,
            global::System.Guid? scimGroupId)
        {
            this.CreatedAt = createdAt ?? throw new global::System.ArgumentNullException(nameof(createdAt));
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Precedence = precedence;
            this.Role = role;
            this.ScimGroupDisplayName = scimGroupDisplayName ?? throw new global::System.ArgumentNullException(nameof(scimGroupDisplayName));
            this.ScimGroupId = scimGroupId;
            this.UpdatedAt = updatedAt ?? throw new global::System.ArgumentNullException(nameof(updatedAt));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ScimOrganizationRoleMapping" /> class.
        /// </summary>
        public ScimOrganizationRoleMapping()
        {
        }

    }
}