
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateScimOrganizationRoleMappingRequest
    {
        /// <summary>
        /// Organization role granted to members of the mapped SCIM group. `viewer` grants read-only organization access and is available only to organizations with viewer roles enabled; other organizations receive a 400 error.<br/>
        /// Example: member
        /// </summary>
        /// <example>member</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.CreateScimOrganizationRoleMappingRequestRoleJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.CreateScimOrganizationRoleMappingRequestRole Role { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scim_group_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid ScimGroupId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateScimOrganizationRoleMappingRequest" /> class.
        /// </summary>
        /// <param name="role">
        /// Organization role granted to members of the mapped SCIM group. `viewer` grants read-only organization access and is available only to organizations with viewer roles enabled; other organizations receive a 400 error.<br/>
        /// Example: member
        /// </param>
        /// <param name="scimGroupId"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateScimOrganizationRoleMappingRequest(
            global::OpenRouter.CreateScimOrganizationRoleMappingRequestRole role,
            global::System.Guid scimGroupId)
        {
            this.Role = role;
            this.ScimGroupId = scimGroupId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateScimOrganizationRoleMappingRequest" /> class.
        /// </summary>
        public CreateScimOrganizationRoleMappingRequest()
        {
        }

    }
}