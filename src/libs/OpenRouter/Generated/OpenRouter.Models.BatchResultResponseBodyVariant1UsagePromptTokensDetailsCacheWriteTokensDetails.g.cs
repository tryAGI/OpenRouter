
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Breakdown of cache_write_tokens by cache TTL. Only returned when the provider bills cache writes by TTL.
    /// </summary>
    public sealed partial class BatchResultResponseBodyVariant1UsagePromptTokensDetailsCacheWriteTokensDetails
    {
        /// <summary>
        /// Cache-write tokens written with a 12-hour TTL.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ttl_12h_tokens")]
        public int? Ttl12hTokens { get; set; }

        /// <summary>
        /// Cache-write tokens written with a 30-minute TTL.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ttl_30m_tokens")]
        public int? Ttl30mTokens { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchResultResponseBodyVariant1UsagePromptTokensDetailsCacheWriteTokensDetails" /> class.
        /// </summary>
        /// <param name="ttl12hTokens">
        /// Cache-write tokens written with a 12-hour TTL.
        /// </param>
        /// <param name="ttl30mTokens">
        /// Cache-write tokens written with a 30-minute TTL.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchResultResponseBodyVariant1UsagePromptTokensDetailsCacheWriteTokensDetails(
            int? ttl12hTokens,
            int? ttl30mTokens)
        {
            this.Ttl12hTokens = ttl12hTokens;
            this.Ttl30mTokens = ttl30mTokens;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchResultResponseBodyVariant1UsagePromptTokensDetailsCacheWriteTokensDetails" /> class.
        /// </summary>
        public BatchResultResponseBodyVariant1UsagePromptTokensDetailsCacheWriteTokensDetails()
        {
        }

    }
}