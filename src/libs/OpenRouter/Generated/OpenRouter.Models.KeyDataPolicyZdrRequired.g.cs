
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Whether this key's account settings or guardrails require Zero Data Retention for models from each lab.<br/>
    /// Example: {"anthropic":true,"google":true,"openai":true,"other":true,"xai":true}
    /// </summary>
    public sealed partial class KeyDataPolicyZdrRequired
    {
        /// <summary>
        /// Anthropic models<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("anthropic")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Anthropic { get; set; }

        /// <summary>
        /// Google models<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("google")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Google { get; set; }

        /// <summary>
        /// OpenAI models<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("openai")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Openai { get; set; }

        /// <summary>
        /// Models from every other author<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("other")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Other { get; set; }

        /// <summary>
        /// SpaceXSI models (author `x-ai`)<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("xai")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Xai { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="KeyDataPolicyZdrRequired" /> class.
        /// </summary>
        /// <param name="anthropic">
        /// Anthropic models<br/>
        /// Example: true
        /// </param>
        /// <param name="google">
        /// Google models<br/>
        /// Example: true
        /// </param>
        /// <param name="openai">
        /// OpenAI models<br/>
        /// Example: true
        /// </param>
        /// <param name="other">
        /// Models from every other author<br/>
        /// Example: true
        /// </param>
        /// <param name="xai">
        /// SpaceXSI models (author `x-ai`)<br/>
        /// Example: true
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public KeyDataPolicyZdrRequired(
            bool anthropic,
            bool google,
            bool openai,
            bool other,
            bool xai)
        {
            this.Anthropic = anthropic;
            this.Google = google;
            this.Openai = openai;
            this.Other = other;
            this.Xai = xai;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="KeyDataPolicyZdrRequired" /> class.
        /// </summary>
        public KeyDataPolicyZdrRequired()
        {
        }

    }
}