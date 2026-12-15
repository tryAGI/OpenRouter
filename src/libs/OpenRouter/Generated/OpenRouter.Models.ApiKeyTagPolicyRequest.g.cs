
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Rules for the tags on every API key in the organization. Each workspace's own rules apply on top. Present only when the management key can view organization settings. Replaced as a whole: send every field. A policy that some workspace could not meet returns 400.<br/>
    /// Example: {"is_admin_defined_keys_only":false,"is_tags_required_on_new_keys":true,"required_tag_keys":["team"]}
    /// </summary>
    public sealed partial class ApiKeyTagPolicyRequest
    {
        /// <summary>
        /// When true, members may tag API keys only with tag keys that already exist: those defined in `/api/v1/api-key-tags` and those already set on one of the organization's API keys.<br/>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_admin_defined_keys_only")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsAdminDefinedKeysOnly { get; set; }

        /// <summary>
        /// When true, every new API key must carry at least one tag, plus each key in `required_tag_keys`.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_tags_required_on_new_keys")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsTagsRequiredOnNewKeys { get; set; }

        /// <summary>
        /// Tag keys every new API key must carry with a non-empty value, lowercased; a tag with the key but no value does not count. Applies only while `is_tags_required_on_new_keys` is true. At most 5, including the organization's own required keys.<br/>
        /// Example: [team]
        /// </summary>
        /// <example>[team]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("required_tag_keys")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> RequiredTagKeys { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiKeyTagPolicyRequest" /> class.
        /// </summary>
        /// <param name="isAdminDefinedKeysOnly">
        /// When true, members may tag API keys only with tag keys that already exist: those defined in `/api/v1/api-key-tags` and those already set on one of the organization's API keys.<br/>
        /// Example: false
        /// </param>
        /// <param name="isTagsRequiredOnNewKeys">
        /// When true, every new API key must carry at least one tag, plus each key in `required_tag_keys`.<br/>
        /// Example: true
        /// </param>
        /// <param name="requiredTagKeys">
        /// Tag keys every new API key must carry with a non-empty value, lowercased; a tag with the key but no value does not count. Applies only while `is_tags_required_on_new_keys` is true. At most 5, including the organization's own required keys.<br/>
        /// Example: [team]
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ApiKeyTagPolicyRequest(
            bool isAdminDefinedKeysOnly,
            bool isTagsRequiredOnNewKeys,
            global::System.Collections.Generic.IList<string> requiredTagKeys)
        {
            this.IsAdminDefinedKeysOnly = isAdminDefinedKeysOnly;
            this.IsTagsRequiredOnNewKeys = isTagsRequiredOnNewKeys;
            this.RequiredTagKeys = requiredTagKeys ?? throw new global::System.ArgumentNullException(nameof(requiredTagKeys));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiKeyTagPolicyRequest" /> class.
        /// </summary>
        public ApiKeyTagPolicyRequest()
        {
        }

    }
}