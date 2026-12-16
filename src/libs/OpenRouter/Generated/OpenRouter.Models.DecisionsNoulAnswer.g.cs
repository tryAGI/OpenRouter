
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DecisionsNoulAnswer
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("confidence")]
        public double? Confidence { get; set; }

        /// <summary>
        /// Supporting excerpts for this answer, when available. An empty array means the provider returned no excerpts.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("evidence")]
        public global::System.Collections.Generic.IList<global::OpenRouter.DecisionsEvidence>? Evidence { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("noul")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Noul { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.DecisionsNoulAnswerTypeJsonConverter))]
        public global::OpenRouter.DecisionsNoulAnswerType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsNoulAnswer" /> class.
        /// </summary>
        /// <param name="noul"></param>
        /// <param name="confidence"></param>
        /// <param name="evidence">
        /// Supporting excerpts for this answer, when available. An empty array means the provider returned no excerpts.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionsNoulAnswer(
            double noul,
            double? confidence,
            global::System.Collections.Generic.IList<global::OpenRouter.DecisionsEvidence>? evidence,
            global::OpenRouter.DecisionsNoulAnswerType type)
        {
            this.Confidence = confidence;
            this.Evidence = evidence;
            this.Noul = noul;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsNoulAnswer" /> class.
        /// </summary>
        public DecisionsNoulAnswer()
        {
        }

    }
}