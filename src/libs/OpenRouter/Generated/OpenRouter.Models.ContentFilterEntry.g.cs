
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// A custom regex content filter that scans request messages for matching patterns.<br/>
    /// Example: {"action":"redact","label":"[API_KEY]","pattern":"\\b(sk-[a-zA-Z0-9]{48})\\b"}
    /// </summary>
    public sealed partial class ContentFilterEntry
    {
        /// <summary>
        /// Action taken when the pattern matches<br/>
        /// Example: block
        /// </summary>
        /// <example>block</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ContentFilterActionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.ContentFilterAction Action { get; set; }

        /// <summary>
        /// Optional label used in redaction placeholders or error messages<br/>
        /// Example: [API_KEY]
        /// </summary>
        /// <example>[API_KEY]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("label")]
        public string? Label { get; set; }

        /// <summary>
        /// Optional name for this pattern, reported in guardrail events as `custom_patterns_detected` so you can tell which pattern matched. The entity type stays `CUSTOM`. Up to 50 letters, numbers, spaces, underscores, hyphens or periods.<br/>
        /// Example: API key
        /// </summary>
        /// <example>API key</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// A regex pattern to match against request content<br/>
        /// Example: \b(sk-[a-zA-Z0-9]{48})\b
        /// </summary>
        /// <example>\b(sk-[a-zA-Z0-9]{48})\b</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("pattern")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Pattern { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ContentFilterEntry" /> class.
        /// </summary>
        /// <param name="action">
        /// Action taken when the pattern matches<br/>
        /// Example: block
        /// </param>
        /// <param name="pattern">
        /// A regex pattern to match against request content<br/>
        /// Example: \b(sk-[a-zA-Z0-9]{48})\b
        /// </param>
        /// <param name="label">
        /// Optional label used in redaction placeholders or error messages<br/>
        /// Example: [API_KEY]
        /// </param>
        /// <param name="name">
        /// Optional name for this pattern, reported in guardrail events as `custom_patterns_detected` so you can tell which pattern matched. The entity type stays `CUSTOM`. Up to 50 letters, numbers, spaces, underscores, hyphens or periods.<br/>
        /// Example: API key
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ContentFilterEntry(
            global::OpenRouter.ContentFilterAction action,
            string pattern,
            string? label,
            string? name)
        {
            this.Action = action;
            this.Label = label;
            this.Name = name;
            this.Pattern = pattern ?? throw new global::System.ArgumentNullException(nameof(pattern));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ContentFilterEntry" /> class.
        /// </summary>
        public ContentFilterEntry()
        {
        }

    }
}