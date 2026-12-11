
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ProviderRoutingConfigVariant2
    {
        /// <summary>
        /// Catalog warnings for entries or models that OpenRouter cannot currently route.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("problems")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::OpenRouter.ProviderRoutingProblem> Problems { get; set; }

        /// <summary>
        /// True when OpenRouter omitted additional model_not_served warnings beyond the cap.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("problems_truncated")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool ProblemsTruncated { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ProviderRoutingConfigVariant2" /> class.
        /// </summary>
        /// <param name="problems">
        /// Catalog warnings for entries or models that OpenRouter cannot currently route.
        /// </param>
        /// <param name="problemsTruncated">
        /// True when OpenRouter omitted additional model_not_served warnings beyond the cap.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ProviderRoutingConfigVariant2(
            global::System.Collections.Generic.IList<global::OpenRouter.ProviderRoutingProblem> problems,
            bool problemsTruncated)
        {
            this.Problems = problems ?? throw new global::System.ArgumentNullException(nameof(problems));
            this.ProblemsTruncated = problemsTruncated;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProviderRoutingConfigVariant2" /> class.
        /// </summary>
        public ProviderRoutingConfigVariant2()
        {
        }

    }
}