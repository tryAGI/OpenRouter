
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Request-level prompt-cache controls. `mode` defaults to "implicit", where OpenAI places an automatic breakpoint in addition to blocks marked with `prompt_cache_breakpoint`. `mode: "explicit"` disables OpenAI-managed breakpoints so only marked blocks are cached. `ttl` sets the minimum cache lifetime for every breakpoint the request writes, in either mode: "30m" (default) or "12h" (billed at the higher 12h cache-write rate). Only supported by OpenAI GPT-5.6 and newer.<br/>
    /// Example: {"mode":"explicit","ttl":"30m"}
    /// </summary>
    public sealed partial class PromptCacheOptions
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.PromptCacheOptionsModeJsonConverter))]
        public global::OpenRouter.PromptCacheOptionsMode? Mode { get; set; }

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
        /// Initializes a new instance of the <see cref="PromptCacheOptions" /> class.
        /// </summary>
        /// <param name="mode"></param>
        /// <param name="ttl"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PromptCacheOptions(
            global::OpenRouter.PromptCacheOptionsMode? mode,
            string? ttl)
        {
            this.Mode = mode;
            this.Ttl = ttl;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PromptCacheOptions" /> class.
        /// </summary>
        public PromptCacheOptions()
        {
        }

    }
}