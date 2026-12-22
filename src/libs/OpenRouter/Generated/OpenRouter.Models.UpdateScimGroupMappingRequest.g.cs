
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateScimGroupMappingRequest
    {
        /// <summary>
        /// Workspace role granted to members of the SCIM group. `viewer` is read-only for the whole workspace and `restricted_viewer` is read-only for the member’s own activity; both are available only to organizations with viewer roles enabled, and other organizations receive a 403 error.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.UpdateScimGroupMappingRequestRoleJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.UpdateScimGroupMappingRequestRole Role { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateScimGroupMappingRequest" /> class.
        /// </summary>
        /// <param name="role">
        /// Workspace role granted to members of the SCIM group. `viewer` is read-only for the whole workspace and `restricted_viewer` is read-only for the member’s own activity; both are available only to organizations with viewer roles enabled, and other organizations receive a 403 error.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateScimGroupMappingRequest(
            global::OpenRouter.UpdateScimGroupMappingRequestRole role)
        {
            this.Role = role;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateScimGroupMappingRequest" /> class.
        /// </summary>
        public UpdateScimGroupMappingRequest()
        {
        }

    }
}