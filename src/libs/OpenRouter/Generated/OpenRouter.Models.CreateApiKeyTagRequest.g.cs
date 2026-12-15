
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Example: {"allowed_values":["ads","infra","search"],"is_values_locked":true,"key":"team"}
    /// </summary>
    public sealed partial class CreateApiKeyTagRequest
    {
        /// <summary>
        /// Approved values for the key, at most 100. Replaces the stored list as a whole.<br/>
        /// Default Value: []<br/>
        /// Example: [ads, infra, search]
        /// </summary>
        /// <example>[ads, infra, search]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowed_values")]
        public global::System.Collections.Generic.IList<string>? AllowedValues { get; set; }

        /// <summary>
        /// When true, members may give this key only a value from `allowed_values`. Locking a key applies across the whole organization. Defaults to false.<br/>
        /// Default Value: false<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_values_locked")]
        public bool? IsValuesLocked { get; set; }

        /// <summary>
        /// The tag key, as API keys carry it (for example `team` in `team:search`). Matched case-insensitively. Must not consist only of periods, so the key works as a URL path segment.<br/>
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
        /// Initializes a new instance of the <see cref="CreateApiKeyTagRequest" /> class.
        /// </summary>
        /// <param name="key">
        /// The tag key, as API keys carry it (for example `team` in `team:search`). Matched case-insensitively. Must not consist only of periods, so the key works as a URL path segment.<br/>
        /// Example: team
        /// </param>
        /// <param name="allowedValues">
        /// Approved values for the key, at most 100. Replaces the stored list as a whole.<br/>
        /// Default Value: []<br/>
        /// Example: [ads, infra, search]
        /// </param>
        /// <param name="isValuesLocked">
        /// When true, members may give this key only a value from `allowed_values`. Locking a key applies across the whole organization. Defaults to false.<br/>
        /// Default Value: false<br/>
        /// Example: true
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateApiKeyTagRequest(
            string key,
            global::System.Collections.Generic.IList<string>? allowedValues,
            bool? isValuesLocked)
        {
            this.AllowedValues = allowedValues;
            this.IsValuesLocked = isValuesLocked;
            this.Key = key ?? throw new global::System.ArgumentNullException(nameof(key));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateApiKeyTagRequest" /> class.
        /// </summary>
        public CreateApiKeyTagRequest()
        {
        }

    }
}