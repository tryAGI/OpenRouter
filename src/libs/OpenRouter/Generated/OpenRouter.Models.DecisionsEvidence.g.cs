
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// A supporting excerpt with offsets in the provider’s formatted input, a relevance score and references to the original input.
    /// </summary>
    public sealed partial class DecisionsEvidence
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int End { get; set; }

        /// <summary>
        /// Original LangSmith references that needed conversion to a path or lacked a complete range. Only references with both offsets also appear in sources.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("native_sources")]
        public global::System.Collections.Generic.IList<global::OpenRouter.DecisionsNativeEvidenceSource>? NativeSources { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("score")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Score { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sources")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::OpenRouter.DecisionsEvidenceSource> Sources { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Start { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Text { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsEvidence" /> class.
        /// </summary>
        /// <param name="end"></param>
        /// <param name="score"></param>
        /// <param name="sources"></param>
        /// <param name="start"></param>
        /// <param name="text"></param>
        /// <param name="nativeSources">
        /// Original LangSmith references that needed conversion to a path or lacked a complete range. Only references with both offsets also appear in sources.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionsEvidence(
            int end,
            double score,
            global::System.Collections.Generic.IList<global::OpenRouter.DecisionsEvidenceSource> sources,
            int start,
            string text,
            global::System.Collections.Generic.IList<global::OpenRouter.DecisionsNativeEvidenceSource>? nativeSources)
        {
            this.End = end;
            this.NativeSources = nativeSources;
            this.Score = score;
            this.Sources = sources ?? throw new global::System.ArgumentNullException(nameof(sources));
            this.Start = start;
            this.Text = text ?? throw new global::System.ArgumentNullException(nameof(text));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsEvidence" /> class.
        /// </summary>
        public DecisionsEvidence()
        {
        }

    }
}