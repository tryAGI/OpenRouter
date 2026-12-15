
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateOrganizationSettingsResponse
    {
        /// <summary>
        /// Example: {"api_key_tag_policy":{"is_admin_defined_keys_only":false,"is_tags_required_on_new_keys":true,"required_tag_keys":["team"]},"id":"org_2dHFtVWx2n56w6HkM0000000000","is_filtered_model_catalog_enabled":true}
        /// </summary>
        /// <example>{"api_key_tag_policy":{"is_admin_defined_keys_only":false,"is_tags_required_on_new_keys":true,"required_tag_keys":["team"]},"id":"org_2dHFtVWx2n56w6HkM0000000000","is_filtered_model_catalog_enabled":true}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.OrganizationSettings Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateOrganizationSettingsResponse" /> class.
        /// </summary>
        /// <param name="data">
        /// Example: {"api_key_tag_policy":{"is_admin_defined_keys_only":false,"is_tags_required_on_new_keys":true,"required_tag_keys":["team"]},"id":"org_2dHFtVWx2n56w6HkM0000000000","is_filtered_model_catalog_enabled":true}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateOrganizationSettingsResponse(
            global::OpenRouter.OrganizationSettings data)
        {
            this.Data = data ?? throw new global::System.ArgumentNullException(nameof(data));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateOrganizationSettingsResponse" /> class.
        /// </summary>
        public UpdateOrganizationSettingsResponse()
        {
        }

    }
}