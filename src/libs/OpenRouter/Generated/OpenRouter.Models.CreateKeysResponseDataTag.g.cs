
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateKeysResponseDataTag
    {
        /// <summary>
        /// Tag key, as it was entered.<br/>
        /// Example: team
        /// </summary>
        /// <example>team</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Key { get; set; }

        /// <summary>
        /// Tag value, as it was entered, or null when the tag is just a key.<br/>
        /// Example: billing
        /// </summary>
        /// <example>billing</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        public string? Value { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateKeysResponseDataTag" /> class.
        /// </summary>
        /// <param name="key">
        /// Tag key, as it was entered.<br/>
        /// Example: team
        /// </param>
        /// <param name="value">
        /// Tag value, as it was entered, or null when the tag is just a key.<br/>
        /// Example: billing
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateKeysResponseDataTag(
            string key,
            string? value)
        {
            this.Key = key ?? throw new global::System.ArgumentNullException(nameof(key));
            this.Value = value;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateKeysResponseDataTag" /> class.
        /// </summary>
        public CreateKeysResponseDataTag()
        {
        }

    }
}