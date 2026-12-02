
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateScimOrganizationRoleMappingResponse
    {
        /// <summary>
        /// Example: {"created_at":"2025-08-24T10:30:00.000Z","id":"scimgrm_2abc123","precedence":1,"role":"member","scim_group_display_name":"Engineering","scim_group_id":"550e8400-e29b-41d4-a716-446655440000","updated_at":"2025-08-24T10:30:00.000Z"}
        /// </summary>
        /// <example>{"created_at":"2025-08-24T10:30:00.000Z","id":"scimgrm_2abc123","precedence":1,"role":"member","scim_group_display_name":"Engineering","scim_group_id":"550e8400-e29b-41d4-a716-446655440000","updated_at":"2025-08-24T10:30:00.000Z"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.ScimOrganizationRoleMapping Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateScimOrganizationRoleMappingResponse" /> class.
        /// </summary>
        /// <param name="data">
        /// Example: {"created_at":"2025-08-24T10:30:00.000Z","id":"scimgrm_2abc123","precedence":1,"role":"member","scim_group_display_name":"Engineering","scim_group_id":"550e8400-e29b-41d4-a716-446655440000","updated_at":"2025-08-24T10:30:00.000Z"}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateScimOrganizationRoleMappingResponse(
            global::OpenRouter.ScimOrganizationRoleMapping data)
        {
            this.Data = data ?? throw new global::System.ArgumentNullException(nameof(data));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateScimOrganizationRoleMappingResponse" /> class.
        /// </summary>
        public CreateScimOrganizationRoleMappingResponse()
        {
        }

    }
}