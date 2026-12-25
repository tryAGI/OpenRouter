
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateKeysResponseDataAllowedIp
    {
        /// <summary>
        /// A label for the address or range. The maximum length is 200 characters.<br/>
        /// Example: Office
        /// </summary>
        /// <example>Office</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("label")]
        public string? Label { get; set; }

        /// <summary>
        /// An IPv4 or IPv6 address, or a CIDR range.<br/>
        /// Example: 203.0.113.0/24
        /// </summary>
        /// <example>203.0.113.0/24</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Value { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateKeysResponseDataAllowedIp" /> class.
        /// </summary>
        /// <param name="value">
        /// An IPv4 or IPv6 address, or a CIDR range.<br/>
        /// Example: 203.0.113.0/24
        /// </param>
        /// <param name="label">
        /// A label for the address or range. The maximum length is 200 characters.<br/>
        /// Example: Office
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateKeysResponseDataAllowedIp(
            string value,
            string? label)
        {
            this.Label = label;
            this.Value = value ?? throw new global::System.ArgumentNullException(nameof(value));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateKeysResponseDataAllowedIp" /> class.
        /// </summary>
        public CreateKeysResponseDataAllowedIp()
        {
        }

    }
}