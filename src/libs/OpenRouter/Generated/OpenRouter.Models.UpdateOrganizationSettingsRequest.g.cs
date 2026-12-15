
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Fields to update. Omitted fields keep their value; send at least one.<br/>
    /// Example: {"api_key_tag_policy":{"is_admin_defined_keys_only":true,"is_tags_required_on_new_keys":true,"required_tag_keys":["team"]}}
    /// </summary>
    public sealed partial class UpdateOrganizationSettingsRequest
    {
        /// <summary>
        /// Rules for the tags on every API key in the organization. Each workspace's own rules apply on top. Present only when the management key can view organization settings. Replaced as a whole: send every field. A policy that some workspace could not meet returns 400.<br/>
        /// Example: {"is_admin_defined_keys_only":false,"is_tags_required_on_new_keys":true,"required_tag_keys":["team"]}
        /// </summary>
        /// <example>{"is_admin_defined_keys_only":false,"is_tags_required_on_new_keys":true,"required_tag_keys":["team"]}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("api_key_tag_policy")]
        public global::OpenRouter.ApiKeyTagPolicyRequest? ApiKeyTagPolicy { get; set; }

        /// <summary>
        /// When true, the signed-in dashboard lists only the models the organization can use. `GET /api/v1/models` called with an API key always returns only the models that key can use, whatever this setting says; anonymous requests receive the public catalog.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_filtered_model_catalog_enabled")]
        public bool? IsFilteredModelCatalogEnabled { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateOrganizationSettingsRequest" /> class.
        /// </summary>
        /// <param name="apiKeyTagPolicy">
        /// Rules for the tags on every API key in the organization. Each workspace's own rules apply on top. Present only when the management key can view organization settings. Replaced as a whole: send every field. A policy that some workspace could not meet returns 400.<br/>
        /// Example: {"is_admin_defined_keys_only":false,"is_tags_required_on_new_keys":true,"required_tag_keys":["team"]}
        /// </param>
        /// <param name="isFilteredModelCatalogEnabled">
        /// When true, the signed-in dashboard lists only the models the organization can use. `GET /api/v1/models` called with an API key always returns only the models that key can use, whatever this setting says; anonymous requests receive the public catalog.<br/>
        /// Example: true
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateOrganizationSettingsRequest(
            global::OpenRouter.ApiKeyTagPolicyRequest? apiKeyTagPolicy,
            bool? isFilteredModelCatalogEnabled)
        {
            this.ApiKeyTagPolicy = apiKeyTagPolicy;
            this.IsFilteredModelCatalogEnabled = isFilteredModelCatalogEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateOrganizationSettingsRequest" /> class.
        /// </summary>
        public UpdateOrganizationSettingsRequest()
        {
        }

    }
}