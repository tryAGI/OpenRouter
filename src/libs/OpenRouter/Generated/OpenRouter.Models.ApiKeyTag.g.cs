
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// An organization-wide tag key definition. It sets which values API keys may carry for the key; the tags on a single API key are set with `PATCH /api/v1/keys/{hash}`.<br/>
    /// Example: {"allowed_values":["ads","infra","search"],"is_values_locked":true,"key":"team"}
    /// </summary>
    public sealed partial class ApiKeyTag
    {
        /// <summary>
        /// Approved values for the key, sorted.<br/>
        /// Example: [ads, infra, search]
        /// </summary>
        /// <example>[ads, infra, search]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowed_values")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> AllowedValues { get; set; }

        /// <summary>
        /// When true, members may give this key only a value from `allowed_values`. Locking a key applies across the whole organization.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_values_locked")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsValuesLocked { get; set; }

        /// <summary>
        /// The tag key, as API keys carry it (for example `team` in `team:search`). Matched case-insensitively.<br/>
        /// Example: team
        /// </summary>
        /// <example>team</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Key { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiKeyTag" /> class.
        /// </summary>
        /// <param name="allowedValues">
        /// Approved values for the key, sorted.<br/>
        /// Example: [ads, infra, search]
        /// </param>
        /// <param name="isValuesLocked">
        /// When true, members may give this key only a value from `allowed_values`. Locking a key applies across the whole organization.<br/>
        /// Example: true
        /// </param>
        /// <param name="key">
        /// The tag key, as API keys carry it (for example `team` in `team:search`). Matched case-insensitively.<br/>
        /// Example: team
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ApiKeyTag(
            global::System.Collections.Generic.IList<string> allowedValues,
            bool isValuesLocked,
            string key)
        {
            this.AllowedValues = allowedValues ?? throw new global::System.ArgumentNullException(nameof(allowedValues));
            this.IsValuesLocked = isValuesLocked;
            this.Key = key ?? throw new global::System.ArgumentNullException(nameof(key));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiKeyTag" /> class.
        /// </summary>
        public ApiKeyTag()
        {
        }

    }
}