
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// The request's `prompt_cache_options` when it set `mode: "explicit"`. Null when the request omitted `prompt_cache_options` or used implicit mode.<br/>
    /// Example: {"mode":"explicit","ttl":"30m"}
    /// </summary>
    public sealed partial class PromptCacheOptionsEcho
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.PromptCacheOptionsEchoModeJsonConverter))]
        public global::OpenRouter.PromptCacheOptionsEchoMode Mode { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ttl")]
        public string? Ttl { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PromptCacheOptionsEcho" /> class.
        /// </summary>
        /// <param name="mode"></param>
        /// <param name="ttl"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PromptCacheOptionsEcho(
            global::OpenRouter.PromptCacheOptionsEchoMode mode,
            string? ttl)
        {
            this.Mode = mode;
            this.Ttl = ttl;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PromptCacheOptionsEcho" /> class.
        /// </summary>
        public PromptCacheOptionsEcho()
        {
        }

    }
}