
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OpenAIResponsesUsageInputTokensDetails
    {
        /// <summary>
        ///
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
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cached_tokens")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int CachedTokens { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIResponsesUsageInputTokensDetails" /> class.
        /// </summary>
        /// <param name="cachedTokens"></param>
        /// <param name="cacheWriteTokens"></param>
        /// <param name="cacheWriteTokensDetails">
        /// Breakdown of `cache_write_tokens` by cache TTL. Only returned when the provider bills cache writes by TTL.<br/>
        /// Example: {"ttl_12h_tokens":1024,"ttl_30m_tokens":0}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIResponsesUsageInputTokensDetails(
            int cachedTokens,
            int? cacheWriteTokens,
            global::OpenRouter.CacheWriteTokensDetails? cacheWriteTokensDetails)
        {
            this.CacheWriteTokens = cacheWriteTokens;
            this.CacheWriteTokensDetails = cacheWriteTokensDetails;
            this.CachedTokens = cachedTokens;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIResponsesUsageInputTokensDetails" /> class.
        /// </summary>
        public OpenAIResponsesUsageInputTokensDetails()
        {
        }

    }
}