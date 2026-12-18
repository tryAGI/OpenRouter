
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DecisionsMultiChoiceAnswer
    {
        /// <summary>
        /// Every selected option key; empty when no option applies.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("choices")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Choices { get; set; }

        /// <summary>
        /// The probability that `choices` is exactly the right set.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("confidence")]
        public double? Confidence { get; set; }

        /// <summary>
        /// The probability that each option applies, judged on its own; they need not sum to 1.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("probabilities")]
        public global::System.Collections.Generic.Dictionary<string, double>? Probabilities { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.DecisionsMultiChoiceAnswerTypeJsonConverter))]
        public global::OpenRouter.DecisionsMultiChoiceAnswerType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsMultiChoiceAnswer" /> class.
        /// </summary>
        /// <param name="choices">
        /// Every selected option key; empty when no option applies.
        /// </param>
        /// <param name="confidence">
        /// The probability that `choices` is exactly the right set.
        /// </param>
        /// <param name="probabilities">
        /// The probability that each option applies, judged on its own; they need not sum to 1.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionsMultiChoiceAnswer(
            global::System.Collections.Generic.IList<string> choices,
            double? confidence,
            global::System.Collections.Generic.Dictionary<string, double>? probabilities,
            global::OpenRouter.DecisionsMultiChoiceAnswerType type)
        {
            this.Choices = choices ?? throw new global::System.ArgumentNullException(nameof(choices));
            this.Confidence = confidence;
            this.Probabilities = probabilities;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsMultiChoiceAnswer" /> class.
        /// </summary>
        public DecisionsMultiChoiceAnswer()
        {
        }

    }
}