
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Breakdown of tokens used in the prompt.
    /// </summary>
    public sealed partial class BatchResultResponseBodyVariant1UsagePromptTokensDetails
    {
        /// <summary>
        /// Tokens used for input audio.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio_tokens")]
        public int? AudioTokens { get; set; }

        /// <summary>
        /// Tokens written to cache. Only returned for models with explicit caching and cache write pricing.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cache_write_tokens")]
        public int? CacheWriteTokens { get; set; }

        /// <summary>
        /// Breakdown of cache_write_tokens by cache TTL. Only returned when the provider bills cache writes by TTL.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cache_write_tokens_details")]
        public global::OpenRouter.BatchResultResponseBodyVariant1UsagePromptTokensDetailsCacheWriteTokensDetails? CacheWriteTokensDetails { get; set; }

        /// <summary>
        /// Tokens cached by the endpoint.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cached_tokens")]
        public int? CachedTokens { get; set; }

        /// <summary>
        /// Tokens used for input files/documents.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("file_tokens")]
        public int? FileTokens { get; set; }

        /// <summary>
        /// Tokens used for input video.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("video_tokens")]
        public int? VideoTokens { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchResultResponseBodyVariant1UsagePromptTokensDetails" /> class.
        /// </summary>
        /// <param name="audioTokens">
        /// Tokens used for input audio.
        /// </param>
        /// <param name="cacheWriteTokens">
        /// Tokens written to cache. Only returned for models with explicit caching and cache write pricing.
        /// </param>
        /// <param name="cacheWriteTokensDetails">
        /// Breakdown of cache_write_tokens by cache TTL. Only returned when the provider bills cache writes by TTL.
        /// </param>
        /// <param name="cachedTokens">
        /// Tokens cached by the endpoint.
        /// </param>
        /// <param name="fileTokens">
        /// Tokens used for input files/documents.
        /// </param>
        /// <param name="videoTokens">
        /// Tokens used for input video.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchResultResponseBodyVariant1UsagePromptTokensDetails(
            int? audioTokens,
            int? cacheWriteTokens,
            global::OpenRouter.BatchResultResponseBodyVariant1UsagePromptTokensDetailsCacheWriteTokensDetails? cacheWriteTokensDetails,
            int? cachedTokens,
            int? fileTokens,
            int? videoTokens)
        {
            this.AudioTokens = audioTokens;
            this.CacheWriteTokens = cacheWriteTokens;
            this.CacheWriteTokensDetails = cacheWriteTokensDetails;
            this.CachedTokens = cachedTokens;
            this.FileTokens = fileTokens;
            this.VideoTokens = videoTokens;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchResultResponseBodyVariant1UsagePromptTokensDetails" /> class.
        /// </summary>
        public BatchResultResponseBodyVariant1UsagePromptTokensDetails()
        {
        }

    }
}