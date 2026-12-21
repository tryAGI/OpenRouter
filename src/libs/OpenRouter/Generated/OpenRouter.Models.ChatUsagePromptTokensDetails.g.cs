
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Detailed prompt token usage
    /// </summary>
    public sealed partial class ChatUsagePromptTokensDetails
    {
        /// <summary>
        /// Audio input tokens
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio_tokens")]
        public int? AudioTokens { get; set; }

        /// <summary>
        /// Tokens written to cache. Only returned for models with explicit caching and cache write pricing.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cache_write_tokens")]
        public int? CacheWriteTokens { get; set; }

        /// <summary>
        /// Breakdown of `cache_write_tokens` by cache TTL. Only returned when the provider bills cache writes by TTL.<br/>
        /// Example: {"ttl_12h_tokens":1024,"ttl_30m_tokens":0}
        /// </summary>
        /// <example>{"ttl_12h_tokens":1024,"ttl_30m_tokens":0}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("cache_write_tokens_details")]
        public global::OpenRouter.CacheWriteTokensDetails? CacheWriteTokensDetails { get; set; }

        /// <summary>
        /// Cached prompt tokens
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cached_tokens")]
        public int? CachedTokens { get; set; }

        /// <summary>
        /// Video input tokens
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("video_tokens")]
        public int? VideoTokens { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ChatUsagePromptTokensDetails" /> class.
        /// </summary>
        /// <param name="audioTokens">
        /// Audio input tokens
        /// </param>
        /// <param name="cacheWriteTokens">
        /// Tokens written to cache. Only returned for models with explicit caching and cache write pricing.
        /// </param>
        /// <param name="cacheWriteTokensDetails">
        /// Breakdown of `cache_write_tokens` by cache TTL. Only returned when the provider bills cache writes by TTL.<br/>
        /// Example: {"ttl_12h_tokens":1024,"ttl_30m_tokens":0}
        /// </param>
        /// <param name="cachedTokens">
        /// Cached prompt tokens
        /// </param>
        /// <param name="videoTokens">
        /// Video input tokens
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ChatUsagePromptTokensDetails(
            int? audioTokens,
            int? cacheWriteTokens,
            global::OpenRouter.CacheWriteTokensDetails? cacheWriteTokensDetails,
            int? cachedTokens,
            int? videoTokens)
        {
            this.AudioTokens = audioTokens;
            this.CacheWriteTokens = cacheWriteTokens;
            this.CacheWriteTokensDetails = cacheWriteTokensDetails;
            this.CachedTokens = cachedTokens;
            this.VideoTokens = videoTokens;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ChatUsagePromptTokensDetails" /> class.
        /// </summary>
        public ChatUsagePromptTokensDetails()
        {
        }

    }
}