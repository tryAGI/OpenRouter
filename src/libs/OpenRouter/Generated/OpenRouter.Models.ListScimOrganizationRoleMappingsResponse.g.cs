
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListScimOrganizationRoleMappingsResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::OpenRouter.ScimOrganizationRoleMapping> Data { get; set; }

        /// <summary>
        /// Whether organization role mapping is enabled for the SCIM directory. Enable it in the dashboard before creating or deleting mappings.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role_mapping_enabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool RoleMappingEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("total_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int TotalCount { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListScimOrganizationRoleMappingsResponse" /> class.
        /// </summary>
        /// <param name="data"></param>
        /// <param name="roleMappingEnabled">
        /// Whether organization role mapping is enabled for the SCIM directory. Enable it in the dashboard before creating or deleting mappings.
        /// </param>
        /// <param name="totalCount"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListScimOrganizationRoleMappingsResponse(
            global::System.Collections.Generic.IList<global::OpenRouter.ScimOrganizationRoleMapping> data,
            bool roleMappingEnabled,
            int totalCount)
        {
            this.Data = data ?? throw new global::System.ArgumentNullException(nameof(data));
            this.RoleMappingEnabled = roleMappingEnabled;
            this.TotalCount = totalCount;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListScimOrganizationRoleMappingsResponse" /> class.
        /// </summary>
        public ListScimOrganizationRoleMappingsResponse()
        {
        }

    }
}