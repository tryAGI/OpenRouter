
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Breakdown of `input_tokens`.
    /// </summary>
    public sealed partial class DecisionsUsageInputTokensDetails
    {
        /// <summary>
        /// Of `input_tokens`, those the provider bills, when it reports them apart from the full count. An endpoint priced on billable tokens charges for this count instead of `input_tokens`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("billable_tokens")]
        public int? BillableTokens { get; set; }

        /// <summary>
        /// Of `input_tokens`, those the provider served from its prompt cache.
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
        /// Initializes a new instance of the <see cref="DecisionsUsageInputTokensDetails" /> class.
        /// </summary>
        /// <param name="cachedTokens">
        /// Of `input_tokens`, those the provider served from its prompt cache.
        /// </param>
        /// <param name="billableTokens">
        /// Of `input_tokens`, those the provider bills, when it reports them apart from the full count. An endpoint priced on billable tokens charges for this count instead of `input_tokens`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionsUsageInputTokensDetails(
            int cachedTokens,
            int? billableTokens)
        {
            this.BillableTokens = billableTokens;
            this.CachedTokens = cachedTokens;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsUsageInputTokensDetails" /> class.
        /// </summary>
        public DecisionsUsageInputTokensDetails()
        {
        }

    }
}