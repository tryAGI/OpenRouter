
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateScimGroupMappingRequest
    {
        /// <summary>
        /// Workspace role granted to members of the SCIM group. `viewer` is read-only for the whole workspace and `restricted_viewer` is read-only for the member’s own activity; both are available only to organizations with viewer roles enabled, and other organizations receive a 403 error.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.CreateScimGroupMappingRequestRoleJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.CreateScimGroupMappingRequestRole Role { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scim_group_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid ScimGroupId { get; set; }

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
        /// Initializes a new instance of the <see cref="CreateScimGroupMappingRequest" /> class.
        /// </summary>
        /// <param name="role">
        /// Workspace role granted to members of the SCIM group. `viewer` is read-only for the whole workspace and `restricted_viewer` is read-only for the member’s own activity; both are available only to organizations with viewer roles enabled, and other organizations receive a 403 error.
        /// </param>
        /// <param name="scimGroupId"></param>
        /// <param name="workspaceId"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateScimGroupMappingRequest(
            global::OpenRouter.CreateScimGroupMappingRequestRole role,
            global::System.Guid scimGroupId,
            global::System.Guid workspaceId)
        {
            this.Role = role;
            this.ScimGroupId = scimGroupId;
            this.WorkspaceId = workspaceId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateScimGroupMappingRequest" /> class.
        /// </summary>
        public CreateScimGroupMappingRequest()
        {
        }

    }
}